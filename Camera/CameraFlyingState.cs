using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFlyingState : CameraState
{
    //public bool FollowTargetRotation;
    private Transform pivot;
    private Transform FollowRotationPivot;
    //replace this with camera
    private Camera CamUnit;

    private Vector3 LookAtPos;
   
    private float AutoXInput;
   
    private float curZ;

    float smoothX;
    float smoothXvelocity;
    float smoothY;
    float smoothYvelocity;
    private float tiltAngle;

    private Vector3 LookDirection;
    public CameraFlyingState(CameraStateMachine _stateMachine, CameraLockOn _cameraLockOn, Camera _camera) : base(_stateMachine, _cameraLockOn, _camera)
    {
    }

    public override void Enter()
    {
        base.Enter();

       /* pivot = cameraLockOn.camTransform.parent;
        LookAtPos = cameraLockOn.target.position;
        curZ = -cameraLockOn.DistanceFromPlayer;

        tiltAngle = 10f;
        AutoXInput = 0f;

        LookDirection = cameraLockOn.transform.forward;

        CamUnit = camera;*/
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        /*Vector3 MPos = cameraLockOn.target.transform.position;

        if (player.GetComponent<Player>().Rigid != null)
            MPos = player.GetComponent<Player>().Rigid.position;

        cameraLockOn.transform.position = MPos + (cameraLockOn.OffsetDirection.up * cameraLockOn.Offset);*/
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        /*if (!cameraLockOn.target)
        {
            return;
        }

        //reset auto input timer
        if (h != 0 || v != 0)
        {
            if (AutoXInput < cameraLockOn.TimeBeforeAutoXInput)
                AutoXInput = cameraLockOn.TimeBeforeAutoXInput;
        }

        HandleRotation(delta, v, h, cameraLockOn.MouseSpeed);
        handlePivotPosition();

        //look at player


        LookAtPos = cameraLockOn.target.position;

        //Vector3 WorldPos = transform.up;

        //get speed based on if we are flying
        float FolSpd = cameraLockOn.FollowRotSpeed;
        *//*if (States == WorldState.Flying)
            FolSpd = FollowRotSpeedFlying;
        else if (States == WorldState.Dead)
            FolSpd = FollowRotSpeed * 0.2f;*//*
        FolSpd = cameraLockOn.FollowRotSpeedFlying;

        Vector3 LerpDir = Vector3.Lerp(cameraLockOn.transform.up, cameraLockOn.target.up, delta * FolSpd);
        cameraLockOn.transform.rotation = Quaternion.FromToRotation(cameraLockOn.transform.up, LerpDir) * cameraLockOn.transform.rotation;

        if (AutoXInput < 0)
        {
            float CorSpd = cameraLockOn.AutoInputCorrectionSpeed;
            *//* if (States == WorldState.Flying)
                 CorSpd = AutoInputCorrectionSpeedFlying;
             else if (States == WorldState.Dead)
                 CorSpd = FollowRotSpeed * 0.2f;*//*
            CorSpd = cameraLockOn.AutoInputCorrectionSpeedFlying;

            tiltAngle = Mathf.Lerp(tiltAngle, 10, CorSpd * delta);
            cameraLockOn.transform.rotation = Quaternion.Slerp(cameraLockOn.transform.rotation, cameraLockOn.target.rotation, CorSpd * delta);
        }
        else
            AutoXInput -= delta;*/
    }

    public void handlePivotPosition()
    {
        /*float targetZ = -cameraLockOn.DistanceFromPlayer;

        curZ = Mathf.Lerp(curZ, targetZ, delta * 10f);

        Vector3 tp = Vector3.zero;
        tp.z = curZ;
        cameraLockOn.camTransform.localPosition = tp;*/
    }

    public void HandleRotation(float d, float v, float h, float speed)
    {
       /* if (cameraLockOn.turnSmoothing > 0)
        {
            smoothY = Mathf.SmoothDamp(smoothY, v, ref smoothYvelocity, cameraLockOn.turnSmoothing);
            smoothX = Mathf.SmoothDamp(smoothX, h, ref smoothXvelocity, cameraLockOn.turnSmoothing);
        }
        else
        {
            smoothX = h;
            smoothY = v;
        }

        tiltAngle -= smoothY * speed;
        tiltAngle = Mathf.Clamp(tiltAngle, cameraLockOn.minAngle, cameraLockOn.maxAngle);
        pivot.localRotation = Quaternion.Euler(tiltAngle, 0, 0);

        if (smoothX != 0)
        {
            cameraLockOn.transform.RotateAround(cameraLockOn.transform.position, cameraLockOn.transform.up, ((smoothX * speed) * 30f) * d);
        }*/
    }
}
