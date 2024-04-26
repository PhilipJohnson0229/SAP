using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CursorLockOn : MonoBehaviour
{
    private Image cursor;
    private Camera mainCamera;
    private CameraLockOn cameraScript;
    private GameObject enemy;
    private ObjectLockOn enemyLockonScript;

    // Start is called before the first frame update
    void Start()
    {
        cursor = GetComponent<Image>();
        mainCamera = GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
        cameraScript = GameObject.FindWithTag("MainCamera").transform.parent.parent.gameObject.GetComponent<CameraLockOn>();
    }

    // Update is called once per frame
    void Update()
    {
        //Set Cursor position
        if (cursor.enabled)
        {
            SetCursorPosition();
        }
        //Enable/Disable cursor.
        EnableDisableCursor();
    }

    private void FixedUpdate()
    {

    }

    /// <summary>
    /// Sets the cursor position on the canvas.
    /// </summary>
    private void SetCursorPosition()
    {
        if(cameraScript.GetEnemyTransform() == null)
        {
            cursor.enabled = false;
        }
        else
        {
            GameObject enemyGameObject = cameraScript.GetEnemyTransform().gameObject;
            if (enemy != enemyGameObject)
            {
                enemy = enemyGameObject;
                enemyLockonScript = enemyGameObject.GetComponent<ObjectLockOn>();
            }
            Vector3 enemyPosition = cameraScript.GetEnemyTransform().position;
            enemyPosition.x = enemyPosition.x + enemyLockonScript.xCursorChange;
            enemyPosition.y = enemyPosition.y + enemyLockonScript.yCursorChange;
            Vector3 screenPosition = mainCamera.WorldToScreenPoint(enemyPosition);
            screenPosition.z = 0;
            cursor.transform.position = screenPosition;
        }
    }

    /// <summary>
    /// Enables and disables cursor depending on if zLocked or not.
    /// </summary>
    private void EnableDisableCursor()
    {
        if (cameraScript.isZLocked() && !cursor.enabled)
        {
            SetCursorPosition();
            cursor.enabled = true;
        }
        else if (!cameraScript.isZLocked() && cursor.enabled)
        {
            cursor.enabled = false;
        }
    }
}
