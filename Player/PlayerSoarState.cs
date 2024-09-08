using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSoarState : PlayerFlyState
{
    public PlayerSoarState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.flightDetials.soar = true;
        //deal with the multiple camers
        player.Cam.SetZLock(false);
        player.Cam.transform.parent = player.transform;
        player.Cam.gameObject.SetActive(false);
        player.CamFol.gameObject.SetActive(true);
        //set animation 
        player.FlyingTimer = player.flightDetials.GlideTime;
        player.flightDetials.ActGravAmt = 0f; //our gravity is returned to the flying amount
        player.flightDetials.FlownAdjustmentLerp = -1;

        //camera set flying state
        player.CamFol.SetFlyingState(1);

        //turn on gravity
        player.Rigid.useGravity = false;
        player.Visual.WindAudio.gameObject.SetActive(true);
    }

    public override void Exit()
    {
        base.Exit();
        Quaternion resetCamPosition = player.transform.rotation;
        resetCamPosition.x = 0;
        resetCamPosition.z = 0;
        player.Cam.transform.rotation = resetCamPosition;

        player.Coli.FloorDis = 0.8f;
        player.InAirTimer = 0f;
        player.fallingDashCount = 1;
    }

    public override void Update()
    {
        base.Update();

        if (player.flightDetials.ActionAirTimer > 0) //reduce air timer 
            return;

        //check wall collision for a crash, if this unit can crash
        bool WallHit = player.Coli.CheckWallSoaring();

        //if we have hit a wall
        if (WallHit)
        {
            //if we are going fast enough to crash into a wall
            if (player.ActSpeed > player.flightDetials.SpeedLimitBeforeCrash)
            {
                Debug.Log("Attempting to stun");
                //stun character
                Stunned(-player.transform.forward);
                return;
            }
        }

        Vector3 Ground = player.Coli.CheckFloor(-Vector3.up);

        if (Ground != Vector3.zero)
        {
            player.Rigid.useGravity = true;
            stateMachine.ChangeState(player.IdleState);
        }

        if (Input.GetButtonDown("Fly"))
        {
            stateMachine.ChangeState(player.PlayerAirLaunchState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        //get velocity to feed to the camera
        float CamVel = 0;
        if (player.Rigid != null)
            CamVel = player.Rigid.velocity.magnitude;
        //change the cameras fov based on speed
        player.CamFol.HandleFov(Del, CamVel);

        player.FixedAnimCtrl(Del);

        //control our direction slightly when falling
        float _xMov = Input.GetAxisRaw("Horizontal");
        float _zMov = Input.GetAxisRaw("Vertical");

        //get our direction of input based on camera position
        Vector3 screenMovementForward = player.CamY.transform.forward;
        Vector3 screenMovementRight = player.CamY.transform.right;
        Vector3 screenMovementUp = player.CamY.transform.up;

        Vector3 h = screenMovementRight * _xMov;
        Vector3 v = screenMovementForward * _zMov;

        Vector3 moveDirection = (v + h).normalized;

        //setup gliding
        if (!Input.GetKey(KeyCode.Space))
        {
            if (player.FlyingTimer > 0) //reduce flying timer 
                player.FlyingTimer -= Del;
        }
        else if (player.FlyingTimer < player.flightDetials.GlideTime)
        {
            //flapping animation
            if (player.FlyingTimer < player.flightDetials.GlideTime * 0.8f)
                //player.Anim.SetTrigger("Flap");

                player.FlyingTimer = player.flightDetials.GlideTime;
        }

        //reduce air timer 
        if (player.flightDetials.ActionAirTimer > 0)
            player.flightDetials.ActionAirTimer -= Del;

        //falling effect
        //player.Visual.FallEffectCheck(Del);

        //falling audio
        player.Visual.WindAudioSetting(Del, player.Rigid.velocity.magnitude);

        //lerp controls
        if (player.flightDetials.FlyingAdjustmentLerp < 1.1)
            player.flightDetials.FlyingAdjustmentLerp += Del * player.flightDetials.FlyingAdjustmentSpeed;

        //lerp speed
        float YAmt = player.Rigid.velocity.y;
        float FlyAccel = player.flightDetials.FlyingAcceleration * player.flightDetials.FlyingAdjustmentLerp;
        float Spd = player.flightDetials.FlyingSpeed;
        if (!player.flightDetials.soar)  //we are not holding fly, slow down
        {
            Spd = player.flightDetials.FlyingMinSpeed;
            if (player.ActSpeed > player.flightDetials.FlyingMinSpeed)
                FlyAccel = player.flightDetials.FlyingDecelleration * player.flightDetials.FlyingAdjustmentLerp;
        }
        else
        {
            //flying effects 
            player.Visual.FlyingFxTimer(Del);
        }

        HandleVelocity(Del, Spd, FlyAccel, YAmt);

        //flying controls
        FlyingCtrl(Del, player.ActSpeed, _xMov, _zMov);
    }

    //handle how our speed is increased or decreased when flying
    void HandleVelocity(float d, float TargetSpeed, float Accel, float YAmt)
    {
        if (player.ActSpeed > player.flightDetials.FlyingSpeed) //we are over out max speed, slow down slower
            Accel = Accel * 0.8f;

        if (YAmt < player.flightDetials.FlyingLowerLimit) //we are flying down! boost speed
        {
            TargetSpeed = TargetSpeed + (player.flightDetials.FlyingVelocityGain * (YAmt * -0.5f));
        }
        else if (YAmt > player.flightDetials.FlyingUpperLimit) //we are flying up! reduce speed
        {
            TargetSpeed = TargetSpeed - (player.flightDetials.FlyingVelocityLoss * YAmt);
            player.ActSpeed -= (player.flightDetials.FlyingVelocityLoss * YAmt) * d;
        }
        //clamp speed
        TargetSpeed = Mathf.Clamp(TargetSpeed, -player.SpeedClamp, player.SpeedClamp);
        //lerp speed
        player.ActSpeed = Mathf.Lerp(player.ActSpeed, TargetSpeed, Accel * d);
    }

    void FlyingCtrl(float d, float Speed, float XMove, float ZMove)
    {
        //input direction 
        float InvertX = -1;
        float InvertY = -1;

        XMove = XMove * InvertX; //horizontal inputs
        ZMove = ZMove * InvertY; //vertical inputs

        //get direction to move character
        player.flightDetials.DownwardDirection = VehicleFlyingDownwardDirection(d, ZMove);
        Vector3 SideDir = VehicleFlyingSideDirection(d, XMove);
        //get our rotation and adjustment speeds
        float rotSpd = player.flightDetials.FlyingRotationSpeed;
        float FlyLerpSpd = player.flightDetials.FlyingAdjustmentSpeed * player.flightDetials.FlyingAdjustmentLerp;

        //lerp mesh slower when not on ground
        RotateSelf(player.flightDetials.DownwardDirection, d, rotSpd);
        RotateMesh(d, SideDir, rotSpd);

        if (player.FlyingTimer < player.flightDetials.GlideTime * 0.7f) //lerp to velocity if not flying
            RotateToVelocity(d, rotSpd * 0.05f);

        Vector3 targetVelocity = player.transform.forward * Speed;
        //push down more when not pressing fly
        if (Input.GetKey(KeyCode.Space))
            player.flightDetials.ActGravAmt = Mathf.Lerp(player.flightDetials.ActGravAmt, player.flightDetials.FlyingGravityAmt, player.flightDetials.FlyingGravBuildSpeed * 4f * d);
        else
            player.flightDetials.ActGravAmt = Mathf.Lerp(player.flightDetials.ActGravAmt, player.flightDetials.GlideGravityAmt, player.flightDetials.FlyingGravBuildSpeed * 0.5f * d);

        targetVelocity -= Vector3.up * player.flightDetials.ActGravAmt;
        //lerp velocity
        Vector3 dir = Vector3.Lerp(player.Rigid.velocity, targetVelocity, d * FlyLerpSpd);
        player.Rigid.velocity = dir;
    }

    Vector3 VehicleFlyingDownwardDirection(float d, float ZMove)
    {
        Vector3 VD = -player.transform.up;

        //up and down input = moving up and down (this effects our downward direction
        if (ZMove > 0.1) //upward tilt
        {
            VD = Vector3.Lerp(VD, -player.transform.forward, d * (player.flightDetials.FlyingUpDownSpeed * ZMove));
        }
        else if (ZMove < -.1) //downward tilt
        {
            VD = Vector3.Lerp(VD, player.transform.forward, d * (player.flightDetials.FlyingUpDownSpeed * (ZMove * -1)));
        }

        //LB and RB input = roll (this effects our downward direction
        if (Input.GetKey(KeyCode.Q)) //left roll
        {
            VD = Vector3.Lerp(VD, -player.transform.right, d * player.flightDetials.FlyingRollSpeed);
        }
        else if (Input.GetKey(KeyCode.E)) //right roll
        {
            VD = Vector3.Lerp(VD, player.transform.right, d * player.flightDetials.FlyingRollSpeed);
        }

        return VD;
    }

    Vector3 VehicleFlyingSideDirection(float d, float XMove)
    {
        Vector3 RollDir = player.transform.forward;

        //rb lb = move left and right (this effects our target direction
        //left right input
        if (XMove > 0.1)
        {
            RollDir = Vector3.Lerp(RollDir, -player.transform.right, d * (player.flightDetials.FlyingLeftRightSpeed * XMove));
        }
        else if (XMove < -.1)
        {
            RollDir = Vector3.Lerp(RollDir, player.transform.right, d * (player.flightDetials.FlyingLeftRightSpeed * (XMove * -1)));
        }
        //bumper input
        if (Input.GetKey(KeyCode.Q))
        {
            RollDir = Vector3.Lerp(RollDir, -player.transform.right, d * player.flightDetials.FlyingLeftRightSpeed * 0.2f);
        }
        else if (Input.GetKey(KeyCode.E))
        {
            RollDir = Vector3.Lerp(RollDir, player.transform.right, d * player.flightDetials.FlyingLeftRightSpeed * 0.2f);
        }

        return RollDir;
    }

    //rotate our upwards direction
    void RotateSelf(Vector3 Direction, float d, float GravitySpd)
    {
        Vector3 LerpDir = Vector3.Lerp(player.transform.up, Direction, d * GravitySpd);
        player.transform.rotation = Quaternion.FromToRotation(player.transform.up, LerpDir) * player.transform.rotation;
    }

    //rotate our left right direction
    void RotateMesh(float d, Vector3 LookDir, float spd)
    {
        Quaternion SlerpRot = Quaternion.LookRotation(LookDir, player.transform.up);
        player.transform.rotation = Quaternion.Slerp(player.transform.rotation, SlerpRot, spd * d);
    }

    //rotate towards the velocity direction
    void RotateToVelocity(float d, float spd)
    {
        Quaternion SlerpRot = Quaternion.LookRotation(player.Rigid.velocity.normalized);
        player.transform.rotation = Quaternion.Slerp(player.transform.rotation, SlerpRot, spd * d);
    }

    //stun our character
    public void Stunned(Vector3 PushDirection)
    {
        Debug.Log("Stunned");
        /*if (Anim)
            Anim.SetBool("Stunned", true);*/

        player.flightDetials.StunTimer = player.flightDetials.StunnedTime;

        //set physics
        player.ActSpeed = 0f;
        player.Rigid.velocity = Vector3.zero;
        player.Rigid.AddForce(PushDirection * player.flightDetials.StunPushBack, ForceMode.Impulse);
        player.flightDetials.DownwardDirection = Vector3.up;
        //we will create a stunned state for this
        player.StateMachine.ChangeState(player.AirState);
    }
}
