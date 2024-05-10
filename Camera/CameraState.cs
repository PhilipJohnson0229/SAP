using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CameraState
{
    protected GameObject player;
    protected float delta;
    protected float stateTimer;

    protected CameraStateMachine stateMachine;
    protected CameraLockOn cameraLockOn;
    protected Camera camera;

    protected float h;
    protected float v;

    public CameraState(CameraStateMachine _stateMachine, CameraLockOn _cameraLockOn, Camera _camera)
    {
        stateMachine = _stateMachine;
        cameraLockOn = _cameraLockOn;
        camera = _camera;
    }

    public virtual void Enter()
    {
        //player = cameraLockOn.player;
    }

    public virtual void Exit()
    {
       
    }

    public virtual void Update()
    {
        h = Input.GetAxis("Mouse X");
        v = Input.GetAxis("Mouse Y");
    }

    public virtual void FixedUpdate()
    {
        delta = Time.deltaTime;
    }
}
