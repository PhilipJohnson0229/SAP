using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraNormalState : CameraState
{
    public CameraNormalState(CameraStateMachine _stateMachine, CameraLockOn _cameraLockOn, Camera _camera) : base(_stateMachine, _cameraLockOn, _camera)
    {
        cameraLockOn = _cameraLockOn;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        /*cameraLockOn.xRotation = 0;
        cameraLockOn.yRotation = 0;
        bool currentZLock = false;

        try { cameraLockOn.xRotation = Input.GetAxis("Mouse X"); }
        catch { cameraLockOn.xRotation = Input.GetAxis("Mouse X"); }
        try { cameraLockOn.yRotation = Input.GetAxis("Mouse Y"); }
        catch { cameraLockOn.yRotation = Input.GetAxis("Mouse Y"); }
        try { currentZLock = Input.GetButtonDown("ZLock"); }
        catch { currentZLock = Input.GetButtonDown("Lock"); }

        cameraLockOn.switchToRightEnemy = Input.GetKeyUp(KeyCode.K);
        cameraLockOn.switchToLeftEnemy = Input.GetKeyUp(KeyCode.J);


        //Looks to lock on to enemies or turns off zlock
        if (currentZLock)
        {
            if (cameraLockOn.zLock) cameraLockOn.zLock = false;
            else cameraLockOn.CheckForEnemy();
        }

        //Check if changing zLock target
        if (cameraLockOn.zLock)
        {
            cameraLockOn.ChangeZLock(cameraLockOn.xRotation, cameraLockOn.yRotation);
        }
        else
        {
            cameraLockOn.enemy = null;
        }

        if (cameraLockOn.switchToLeftEnemy)
        {
            cameraLockOn.enemy = cameraLockOn.FindNextLeftEnemy();
        }

        if (cameraLockOn.switchToRightEnemy)
        {
            cameraLockOn.enemy = cameraLockOn.FindNextRightEnemy();
        }*/
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        //Move the position of the rig.
        //cameraLockOn.MoveCamera();
        //Rotate the rig and pivot
        //cameraLockOn.RotateCamera();
    }
}
