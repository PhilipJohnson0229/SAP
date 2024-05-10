using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraLockOn : MonoBehaviour
{
    private float xRotation;
    private float yRotation;
    private GameObject player;
    private GameObject pivot;
    public GameObject mainCamera;
    private Camera mainCameraComponent;
    [SerializeField] private float rotationSpeed = 10;
    [Range(.5f, 3)] [SerializeField] private float cameraMoveTime = 1.3f;
    private bool zLock;
    [Range(-90.0f, -40.0f)] [SerializeField] private float minYRotation = -60.0f;
    [Range(0.0f, 90.0f)] [SerializeField] private float maxYRotation = 75.0f;
    [Range(5.0f, 70.0f)] [SerializeField] private float lockOnLooseness = 15.0f;
    private bool changedZLock;
    bool switchToLeftEnemy;
    bool switchToRightEnemy;
    private List<Transform> seenEnemies = new List<Transform>();

    public Transform enemy;
    public float ZLockDistance = 25.0f;
    public float ZUnlockDistance = 30.0f;
    public Vector3 offset;
    public Vector3 startingPos;
    public Quaternion startingRot;


    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        transform.position = player.transform.position;
        transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
        mainCamera = transform.GetChild(0).GetChild(0).gameObject;
        mainCameraComponent = mainCamera.GetComponent<Camera>();
        xRotation = 0;
        yRotation = 0;
        zLock = false;
        pivot = transform.GetChild(0).gameObject;
        enemy = null;
        changedZLock = false;
        if (ZLockDistance > ZUnlockDistance) ZUnlockDistance = ZLockDistance;
    }

    // Update is called once per frame
    void Update()
    {
        xRotation = 0;
        yRotation = 0;
        bool currentZLock = false;

        try { xRotation = Input.GetAxis("Mouse X"); }
        catch { xRotation = Input.GetAxis("Mouse X"); }
        try { yRotation = Input.GetAxis("Mouse Y"); }
        catch { yRotation = Input.GetAxis("Mouse Y"); }
        try { currentZLock = Input.GetButtonDown("ZLock"); }
        catch { currentZLock = Input.GetButtonDown("Lock"); }

        switchToRightEnemy = Input.GetKeyUp(KeyCode.K);
        switchToLeftEnemy = Input.GetKeyUp(KeyCode.J);


        //Looks to lock on to enemies or turns off zlock
        if (currentZLock)
        {
            if (zLock) zLock = false;
            else CheckForEnemy();
        }

        //Check if changing zLock target
        if (zLock)
        {
            ChangeZLock(xRotation, yRotation);
        }
        else
        {
            enemy = null;
        }

        if (switchToLeftEnemy)
        {
            this.enemy = FindNextLeftEnemy();
        }

        if(switchToRightEnemy)
        {
            this.enemy = FindNextRightEnemy();
        }
    }

    private void FixedUpdate()
    {
        //Move the position of the rig.
        MoveCamera();
        //Rotate the rig and pivot
        RotateCamera();

    }

    private void MoveCamera()
    {
        float time = cameraMoveTime * .05f;
        Vector3[] vector3s = new Vector3[4];
        vector3s[0] = vector3s[1] = gameObject.transform.position;
        vector3s[1] = player.transform.position;
        vector3s[3].x = Mathf.SmoothDamp(vector3s[0].x, vector3s[1].x, ref vector3s[2].x, time);
        vector3s[3].y = Mathf.SmoothDamp(vector3s[0].y, vector3s[1].y, ref vector3s[2].y, time);
        vector3s[3].z = Mathf.SmoothDamp(vector3s[0].z, vector3s[1].z, ref vector3s[2].z, time);
        gameObject.transform.position = vector3s[3];
    }


    /// <summary>
    /// Changes the ZLock target when pressing a direction
    /// </summary>
    private void ChangeZLock(float x, float y)
    {
        if (!changedZLock && (Mathf.Abs(x) > 0.5f || Mathf.Abs(y) > 0.5f))
        {
            changedZLock = true;
            y *= -1;
            float angle = Vector3.Angle(Vector3.right, new Vector3(x, y, 0));
            if (y < 0) angle = 180 + (180 - angle);

            Transform nextEnemy = null;
            List<Transform> allEnemies = new List<Transform>();
            List<float> allAngles = new List<float>();
            List<float> allDistances = new List<float>();
            float angleDifference = 360.0f;
            Vector3 enemyPoint = mainCameraComponent.WorldToViewportPoint(enemy.position);
            foreach (Transform otherEnemy in seenEnemies)
            {
                if (otherEnemy == enemy) continue;
                Vector3 viewportPoint = mainCameraComponent.WorldToViewportPoint(otherEnemy.position);
                float currHorizontaltValue = viewportPoint.x - enemyPoint.x;
                float currVerticalValue = viewportPoint.y - enemyPoint.y;
                float currAngle = Vector3.Angle(Vector3.right, new Vector3(currHorizontaltValue * 100, currVerticalValue * 100, 0));
                if (currVerticalValue < 0) currAngle = 180 + (180 - currAngle);
                float currDistance = Vector3.Distance(new Vector3(enemyPoint.x, enemyPoint.y, 0), new Vector3(viewportPoint.x, viewportPoint.y, 0));
                currAngle = Mathf.Abs(angle - currAngle);
                float reverseAngle = 360 - currAngle;
                if (reverseAngle < currAngle) currAngle = reverseAngle;
                if(currAngle < 90)
                {
                    allEnemies.Add(otherEnemy);
                    allAngles.Add(currAngle);
                    allDistances.Add(currDistance);
                    if(currAngle < angleDifference)
                    {
                        angleDifference = currAngle;
                    }
                }

            }
            float shortDistance = 1;
            for(int i = 0; i < allAngles.Count; i++)
            {
                if(Mathf.Abs(allAngles[i] - angleDifference) <= 10.0f)
                {
                    if(allDistances[i] < shortDistance)
                    {
                        shortDistance = allDistances[i];
                        nextEnemy = allEnemies[i];
                    }
                }
            }

            if (nextEnemy != null) enemy = nextEnemy;
        }

        //Reset capability to change z lock
        if (Mathf.Abs(x) < .5f && Mathf.Abs(y) < .5f)
        {
            changedZLock = false;
        }

    }


    /// <summary>
    /// Checks for enemies. If at least one is visible, zLock onto it.
    /// Otherwise, make camera face the player direction.
    /// </summary>
    private void CheckForEnemy()
    {
        if (seenEnemies.Count > 0)
        {
            enemy = FindCenterEnemy();
            zLock = true;
        }
        else
        {
            Vector3 lookat = player.transform.position + player.transform.forward;
            IEnumerator pointCamera = PointCameraOverTime(lookat);
            StartCoroutine(pointCamera);
        }
    }

    private IEnumerator PointCameraOverTime(Vector3 lookat)
    {
        float timePassed = 0.0f;
        while (timePassed < .25f)
        {
            lookAt(gameObject, lookat, "y", 1.5f);
            timePassed += Time.deltaTime;
            yield return null;
        }
    }

    private void lookAt(GameObject target, Vector3 lookat, string axis, float time)
    {
        time = time * .15f;
        time *= .05f;
        Vector3[] vector3s = new Vector3[5];
        vector3s[0] = target.transform.eulerAngles;
        target.transform.LookAt(lookat, Vector3.up);
        vector3s[1] = target.transform.eulerAngles;
        vector3s[1].x += 12;
        target.transform.eulerAngles = vector3s[0];

        //calculate:
        vector3s[3].x = Mathf.SmoothDampAngle(vector3s[0].x, vector3s[1].x, ref vector3s[2].x, time);
        vector3s[3].y = Mathf.SmoothDampAngle(vector3s[0].y, vector3s[1].y, ref vector3s[2].y, time);
        vector3s[3].z = Mathf.SmoothDampAngle(vector3s[0].z, vector3s[1].z, ref vector3s[2].z, time);

        //apply:
        target.transform.eulerAngles = vector3s[3];
        if (axis != null)
        {
            vector3s[4] = target.transform.eulerAngles;
            switch (axis)
            {
                case "x":
                    vector3s[4].y = vector3s[0].y;
                    vector3s[4].z = vector3s[0].z;
                    break;
                case "y":
                    vector3s[4].x = vector3s[0].x;
                    vector3s[4].z = vector3s[0].z;
                    break;
                case "z":
                    vector3s[4].x = vector3s[0].x;
                    vector3s[4].y = vector3s[0].y;
                    break;
            }

            //apply axis restriction:
            target.transform.eulerAngles = vector3s[4];
        }
    }


    /// <summary>
    /// Rotates the object.
    /// </summary>
    /// <param name="obj">Object.</param>
    /// <param name="rotateTo">Rotate to.</param>
    /// <param name="isLocal">If set to <c>true</c> is local.</param>
    private void rotateObject(GameObject obj, Vector3 rotateTo, bool isLocal)
    {
        float time = .05f;
        Vector3[] vector3s = new Vector3[4];
        if (isLocal) vector3s[0] = obj.transform.localEulerAngles;
        else vector3s[0] = obj.transform.eulerAngles;
        vector3s[1] = rotateTo;
        vector3s[3].x = Mathf.SmoothDampAngle(vector3s[0].x, vector3s[1].x, ref vector3s[2].x, time);
        vector3s[3].y = Mathf.SmoothDampAngle(vector3s[0].y, vector3s[1].y, ref vector3s[2].y, time);
        vector3s[3].z = Mathf.SmoothDampAngle(vector3s[0].z, vector3s[1].z, ref vector3s[2].z, time);
        if (isLocal) obj.transform.localEulerAngles = vector3s[3];
        else obj.transform.eulerAngles = vector3s[3];
    }

    /// <summary>
    /// Removes the enemy from the seeable list.
    /// Moves ZLock onto closest enemy if available.
    /// </summary>
    /// <param name="currEnemy">Curr enemy.</param>
    public void removeEnemy(Transform currEnemy)
    {
        //Remove enemy from list
        seenEnemies.Remove(currEnemy);

        //if the enemy being removed is the locked on enemy
        if (this.enemy == currEnemy)
        {
            //Check if another enemy can be locked on to
            if (seenEnemies.Count > 0)
            {
                //Finds the closest enemy to lock on to and make them the new enemy
                this.enemy = FindCenterEnemy();
            }
            //Otherwise, remove z lock
            else
            {
                enemy = null;
                zLock = false;
            }
        }
    }

    /// <summary>
    /// Finds the closest enemy.
    /// </summary>
    /// <returns>The closest enemy.</returns>
    private Transform FindCenterEnemy()
    {
        float bestLockOnLevel = Mathf.Infinity;
        Transform centerEnemy = null;
        foreach (Transform otherEnemy in seenEnemies)
        {
            Vector3 viewportPoint = mainCameraComponent.WorldToViewportPoint(otherEnemy.position);
            float x = Mathf.Abs(viewportPoint.x - 0.5f);
            float y = Mathf.Abs(viewportPoint.y - 0.5f);
            float z = viewportPoint.z / ZLockDistance;
            float lockOnLevel = x + y + z;
            if (lockOnLevel < bestLockOnLevel)
            {
                centerEnemy = otherEnemy;
                bestLockOnLevel = lockOnLevel;
            }
        }
        return centerEnemy;
    }

    /// <summary>
    /// Finds the closest enemy to the right of the current Enemy
    /// </summary>
    /// <returns>The next right enemy.</returns>
    private Transform FindNextRightEnemy()
    {
        float closestRightAngle = -1;
        Transform closestRightEnemy = enemy;
        foreach (Transform otherEnemy in seenEnemies)
        {
            if (otherEnemy == enemy) continue;
            float angle = findAngle(enemy.position - mainCamera.transform.position, otherEnemy.position - mainCamera.transform.position, mainCamera.transform.up);
            if (angle > 0 && (closestRightAngle == -1 || angle < closestRightAngle))
            {
                closestRightEnemy = otherEnemy;
                closestRightAngle = angle;
            }
        }
        Debug.Log(closestRightEnemy.name + "was found");
        return closestRightEnemy;
    }


    /// <summary>
    /// Finds the closest enemy to the left of the current Enemy
    /// </summary>
    /// <returns>The next left enemy.</returns>
    private Transform FindNextLeftEnemy()
    {
        float closestLeftAngle = 1;
        Transform closestLeftEnemy = enemy;
        foreach (Transform otherEnemy in seenEnemies)
        {
            if (otherEnemy == enemy) continue;
            float angle = findAngle(enemy.position - mainCamera.transform.position, otherEnemy.position - mainCamera.transform.position, mainCamera.transform.up);
            if (angle < 0 && (closestLeftAngle == 1 || angle > closestLeftAngle))
            {
                closestLeftEnemy = otherEnemy;
                closestLeftAngle = angle;
            }
        }
        return closestLeftEnemy;
    }

    /// <summary>
    /// Finds a psuedo-angle between two vectors. Not the actual angle but relatively the same.
    /// Positive is to the right. Negative is to the left.
    /// </summary>
    /// <returns>The angle.</returns>
    /// <param name="fwd">Fwd.</param>
    /// <param name="targetDir">Target dir.</param>
    /// <param name="up">Up.</param>
    private float findAngle(Vector3 fwd, Vector3 targetDir, Vector3 up)
    {
        Vector3 perp = Vector3.Cross(fwd, targetDir);
        float dir = Vector3.Dot(perp, up);
        return dir;
    }

    /// <summary>
    /// Allows the player to control the camera
    /// </summary>
    private void freeCamControl()
    {
        //Rotate the rig around y axis
        Vector3 rigRotateTo = transform.eulerAngles;
        rigRotateTo.y += xRotation * rotationSpeed;
        rotateObject(gameObject, rigRotateTo, false);

        //Rotate the pivot around the x axis
        Vector3 pivotRotateTo = pivot.transform.localEulerAngles;
        //Correct eurler angles to go negative instead of going from 0 to 360 when subtracting;
        if (pivotRotateTo.x > 90.0f) pivotRotateTo.x -= 360.0f;
        pivotRotateTo.x = Mathf.Clamp(pivotRotateTo.x + yRotation * rotationSpeed, minYRotation + 15.0f, maxYRotation - 15.0f);
        rotateObject(pivot, pivotRotateTo, true);
    }


    /// <summary>
    /// Z locks the camera on the enemy
    /// </summary>
    private void ZLock()
    {
        Vector3 rotateTo = enemy.position;
        lookAt(gameObject, rotateTo, "y", lockOnLooseness);
        lookAt(pivot, rotateTo, "x", lockOnLooseness);

        /*// Check if angle exceeds the threshold or player's X rotation is too extreme
        if (player.transform.eulerAngles.x > 80f || player.transform.eulerAngles.x < -80f)
        {
            // Release target lock or adjust camera behavior
            zLock = false;
        }*/
    }

    /// <summary>
    /// Rotates the camera depending on Zlock
    /// </summary>
    private void RotateCamera()
    {
        if (zLock && enemy != null) ZLock();
        else freeCamControl();

    }

    /// <summary>
    /// Returns if the camera is zLocked or not.
    /// </summary>
    /// <returns><c>true</c>, if Z Locked, <c>false</c> otherwise.</returns>
    public bool isZLocked()
    {
        return zLock;
    }

    public void SetZLock(bool value)
    {
        zLock = value;
    }

    /// <summary>
    /// Gets the enemy transform that is currently zlocked.
    /// </summary>
    /// <returns>The enemy transform or null if not z locked.</returns>
    public Transform GetEnemyTransform()
    {
        if (enemy != null)
        {
            return enemy;
        }
        return null;
    }

    public void AddEnemyToSeenList(Transform newEnemy)
    {
        seenEnemies.Add(newEnemy);
    }

    public void ResetCamPos()
    {
        mainCamera.transform.position = startingPos;
        mainCamera.transform.localRotation = Quaternion.identity;
    }
}
