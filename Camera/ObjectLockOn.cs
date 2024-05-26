using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectLockOn : MonoBehaviour
{
    private bool isInList; //If the enemy is in the enemy list in FreeLookCamera
    private Transform mainCameraTransform;
    private Camera mainCamera;
    private CameraLockOn cameraScript;
    private LayerMask layers;
    [SerializeField] private bool canBeLockedOn = true;

    public string[] layernames = { "Terrain" };
    public float xCursorChange = 0.0f;
    public float yCursorChange = 0.0f;

    [SerializeField]
    private Enemy entity;

    private void Start()
    {
        mainCamera = GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
        mainCameraTransform = mainCamera.transform;
        cameraScript = mainCameraTransform.parent.parent.gameObject.GetComponent<CameraLockOn>();
        layers = LayerMask.GetMask(layernames);
        isInList = false;
        entity = GetComponentInParent<Enemy>();
    }

    private void Update()
    {
        Transform enemy = cameraScript.GetEnemyTransform();
        float distancefromCamera = Vector3.Distance(transform.position, mainCameraTransform.position);
        float ZLockDistance = cameraScript.ZLockDistance;
        float ZUnlockDistance = cameraScript.ZUnlockDistance;

        //Not already in list, and are rendered by camera, and not blocked by the terrain, and less than zlock distance away, and canBeLockedOn
        if (!isInList &&
            amIVisible() && 
            !Physics.Linecast(mainCameraTransform.position, new Vector3(transform.position.x, transform.position.y + yCursorChange, transform.position.z), layers) &&
            distancefromCamera <= ZLockDistance &&
            canBeLockedOn)
        {
            cameraScript.AddEnemyToSeenList(transform);
            isInList = true;
            //entity.Fx.ShowHealthBar();
        }

        //Locked on enemy and is too far
        if(enemy == transform && (!amIVisible() || distancefromCamera > ZUnlockDistance))
        {
            cameraScript.removeEnemy(transform);
            isInList = false;
        }

        //Not locked on enemy and something gets in the way or is too far
        else if (enemy != transform && isInList && (!amIVisible() || distancefromCamera > ZLockDistance || Physics.Linecast(mainCameraTransform.position, new Vector3(transform.position.x, transform.position.y + yCursorChange, transform.position.z), layers)))
        {
            cameraScript.removeEnemy(transform);
            isInList = false;
        }

        if (enemy == transform)
        {
            entity.Fx.ShowHealthBar();
        }
        else
        {
            entity.Fx.HideHealthBar();
        }
    }


    //Checks if the camera can see the enemy
    bool amIVisible()
    {
        Vector3 viewportPoint = mainCamera.WorldToViewportPoint(transform.position);
        if (viewportPoint.x < 0 || viewportPoint.x > 1.0) return false;
        if (viewportPoint.y < 0 || viewportPoint.y > 1.0) return false;
        if (viewportPoint.z < 0) return false;
        return true;
    }

    public void removeLockOnCapability()
    {
        cameraScript.removeEnemy(transform);
        isInList = false;
        canBeLockedOn = false;
    }

    public void addLockOnCapability()
    {
        canBeLockedOn = true;
    }
}
