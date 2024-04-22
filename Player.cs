using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    //States
    public PlayerStateMachine StateMachine { get; private set; }
    public PlayerIdleState IdleState { get; private set; }
    public PlayerGroundedState GroundedState { get; private set; }
    public PlayerMoveState MoveState { get; private set; }
    public PlayerAirState AirState { get; private set; }
    public PlayerGrabLedgeState GrabLedgeState { get; private set; }
    public PlayerClimbLedgeState ClimbLedgeState { get; private set; }
    public PlayerWallRunState WallRunState { get; private set; }
    public PlayerWallJumpState WallJumpState { get; private set; }
    public PlayerDeathState DeathState { get; private set; }
    public PlayerJumpState JumpState { get; private set; }
    public PlayerSlideState SlideState { get; private set; }
    public PlayerCollision Coli { get; private set; }

    //Major Components
    public Rigidbody Rigid { get; private set; }
    public Animator Anim { get; private set; }
    public CameraCtrl Cam { get; private set; }
    public PlayerVisual Visual { get; private set; }

    //for now we need this for the animations
    public enum PlayerStates
    {
        Grounded,//on the ground
        InAir, //in the air
        OnWalls, //running on the walls
        LedgeGrab, //pulling up a ledge
        Sliding, //Sliding Along the ground
        Death, //this unit is dead
    }

    [Header("Physics")]
    public float MaxSpeed; //how fast we run forward
    public float SpeedClamp;//how fast we can possibly be
    [Range(0, 1)]
    public float InAirControl; //how much control you have over your movement direction when in air

    public float ActSpeed; //how much speed is applied to the rigidbody
    public float Acceleration; //how fast we build speed
    public float Decceleration; //how fast we slow down
    public float DirectionControl = 8; //how much control we have over changing direction
    public float AdjustMentCtrl = 1; //a lerp for how much control we have over our character
    //we will remove this when were done with the refactor
    public PlayerStates CurrentState; //the current state the player is in
    public float InAirTimer; //how long we are in the air for (this is for use when wall running or falling off the ground
    public float OnGroundTimer; //how long we are on the ground for
    public float SlidingTimer; //how long we are sliding
    public float Stickyness; //how much we stick to the ground

    [Header("SlopeMovement")]
    public float MaxSlopeAmt; //the max  slope that will influence our player
    public float MinSlopeAmt; //the smallest slope that will influence our player
    public float SlopeSpeedGain; //the max speed we can add to our controller
    public float SlopeSpeedLoss; //the min speed we can add to our controller

    [Header("DistanceCheck")]
    public float SpeedNeededToCheck; //how fast we must be going to check distance
    public float TimeBtwSpeedChecks; //how frequently we check for distance between positions
    public float SpeedCheckTime; //actual timer
    public Vector3 LastPosition; //the last position we were at
    public float DistanceNeeded; //the distance needed for are player to move

    [Header("Turning")]
    public float TurnSpeed; //how fast we turn when on the ground
    public float TurnSpeedInAir; //how fast we turn when in air
    public float TurnSpeedSliding; //how fast we are when sliding
    public float TurnSpeedOnWalls; //how fast we are when running on a wall


    [Header("Jumping")]
    public float MaxSpeedBoostOnJump;
    public float JumpHeight; //how high we jump
    [Header("BackFlip")]
    public float BackFlipHeight; //how high a backflip is
    public float BackFlipBackwards; //how far backwards we go on backflip
    [Header("Leap")]
    public float LeapHeight; //how high up our leap is
    public float LeapForwards; //for far forwards our leep is

    [Header("Better Jumping")]
    public float JumpHoldAmt; //how much holding jump adds to a jump 
    public float JumpHoldTime; //how long we can hold jump for
    public float fallMultiplier = 2.5f; //multiplier to falling 
    public float lowJumpMultiplier = 2f; //multiplier to begining of jump

    [Header("Wall Runs")]
    public float SpeedBeforeWallRun; //how fast we must be before wall running
    public float WallRunTime = 2f; //how long we can run on walls
    public float ActWallRunTime = 0; //how long we are actually on a wall
    public float TimeBeforeWallRun = 0.2f; //how long we have to be in the air before we can wallrun
    public float WallRunUpwardsMovement = 2f; //how much we move up a wall when running on it (make this 0 to just slightly move down a wall we run on
    public float WallRunSpeedAcceleration = 2f; //how quickly we build speed to run up walls
    public Vector3 WallNormal; //direction of the wall

    [Header("Crouching")]
    public float CrouchSpeed = 10; //how fast we move when crouching
    public bool Crouch;  //if we are crouching

    [Header("Sliding")]
    public float SlideAmt; //how far we slide when pressing crouch
    public float SlideSpeedLimit; //how fast we have to be traveling before a crouch will stop
    public float SpeedBeforeSlide; //how fast we are going before we can slide
    public float SlideTime; //how long we can slide for

    [Header("WallGrabbing")]
    public float PullUpTime; //the time it takes to pull onto a ledge
    public float ActPullTm; //the actual time it takes to pull up a ledge
    public Vector3 OrigPos; //the original Position before grabbing a ledge
    public Vector3 LedgePos; //the ledge position to move to

    [Header("Respawn")]
    public float TimeBtwRespawn;
    public float RespawnTimer;
    public RespawnPoint LastRespawn;

    public Text debugTest;

    private void Awake()
    {
        //initialize states
        StateMachine = new PlayerStateMachine();
        IdleState = new PlayerIdleState(this, StateMachine, "Idle");
        MoveState = new PlayerMoveState(this, StateMachine, "Move");
        JumpState = new PlayerJumpState(this, StateMachine, "Jump");
        GrabLedgeState = new PlayerGrabLedgeState(this, StateMachine, "GrabLedge");
        AirState = new PlayerAirState(this, StateMachine, "Jump");
        WallRunState = new PlayerWallRunState(this, StateMachine, "WallSlide");
        WallJumpState = new PlayerWallJumpState(this, StateMachine, "WallJump");
        DeathState = new PlayerDeathState(this, StateMachine, "Die");
        SlideState = new PlayerSlideState(this, StateMachine, "Slide");
    }

    // Start is called before the first frame update
    void Start()
    {
        Coli = GetComponent<PlayerCollision>();      
        Rigid = GetComponent<Rigidbody>();
        Anim = GetComponentInChildren<Animator>();
        Visual = GetComponent<PlayerVisual>();
        Cam = GetComponentInChildren<CameraCtrl>();
        Cam.GetComponent<CameraCtrl>().Setup(this.transform);
        Cam.transform.parent = null;

        StateMachine.Initialize(IdleState);
    }

    // Update is called once per frame
    void Update()
    {
        StateMachine.currentState.Update();

        AnimCtrl();

        debugTest.text = "Current State: " + StateMachine.currentState;
    }

    public void AnimCtrl()
    {
       //current animated state
        int State = 0;
        if (CurrentState == PlayerStates.InAir)
            State = 1;
        else if (CurrentState == PlayerStates.OnWalls)
            State = 2;
        else if (CurrentState == PlayerStates.LedgeGrab)
            State = 3;
        else if (CurrentState == PlayerStates.Sliding)
            State = 4;
        else if (CurrentState == PlayerStates.Death)
            State = 5;

        Anim.SetInteger("State", State);
        Anim.SetBool("Crouching", Crouch);

        Vector3 Vel = transform.InverseTransformDirection(Rigid.velocity);
        Anim.SetFloat("XVelocity", Vel.x);
        Anim.SetFloat("ZVelocity", Vel.z);
        Anim.SetFloat("YVelocity", Rigid.velocity.y);
        Anim.SetFloat("Speed", ActSpeed);
    }

    private void FixedUpdate()
    {
        StateMachine.currentState.FixedUpdate();
    }

    void SpeedBoost(float Amt)
    {
        //add to our speed
        ActSpeed += Amt;
        //stop crouching if we are
        if(Crouch)
            StopCrouching();
    }

    public void BounceForce(float Amt, Vector3 Dir)
    {
        //add force
        Rigid.AddForce(Dir * Amt, ForceMode.Impulse); 
        //set our adjustment to 0
        AdjustMentCtrl = 0;
    }

    //lerp our current speed to our set max speed, by how much we are pressing the horizontal and vertical input
    public void LerpSpeed(float InputMag, float D, float TargetSpeed, float SlopeBoost)
    {
        if (InputMag == 0 && ActSpeed == 0) //do not lerp on no speed
            return;
        else if (InputMag == 0 && ActSpeed < 0.1)
            ActSpeed = 0;

        //multiply our speed by our input amount
        float LerpAmt = TargetSpeed * InputMag;
        //get our acceleration (if we should speed up or slow down
        float Accel = Acceleration;
        if (InputMag == 0)
            Accel = Decceleration;

        //increase our actual speed by any slope boost
        if (SlopeBoost != 0)
            LerpAmt += SlopeBoost;

        //lerp by a factor of our acceleration
        ActSpeed = Mathf.Lerp(ActSpeed, LerpAmt, D * Accel);
        //add boost
        ActSpeed += SlopeBoost * D;
        //clamp speed
        ActSpeed = Mathf.Clamp(ActSpeed, -SpeedClamp, SpeedClamp);
    }

    //when in the air or on a wall, we set our action speed to the velocity magnitude, this is so that when we reach the ground again, our speed will carry over our momentum
    void SetSpeedToVelocity()
    {
        float Mag = new Vector2(Rigid.velocity.x, Rigid.velocity.z).magnitude;
        ActSpeed = Mag;
    }

    public Vector3 CheckWalls(Vector3 Dir)
    {
        if (Dir == Vector3.zero) //if no direction input we are not wall running
            return Vector3.zero;

        if (ActWallRunTime >= WallRunTime) //if our wall run timer is more than the amount we can run on walls for, we cannot wall run
            return Vector3.zero;

        if (ActSpeed < SpeedBeforeWallRun) //if we are not fast enough to wall run
            return Vector3.zero;

        Vector3 WallCol = Coli.CheckWall(Dir);

        //set our wall direction
        WallNormal = WallCol;

        return WallCol;
    }

    //this needs to stay here because we pass in the ledge
    public void LedgeGrab(Vector3 Ledge)
    {
        //set our ledge position
        LedgePos = Ledge;
        OrigPos = transform.position;
        //reset ledge grab time
        ActPullTm = 0;
        //remove speed and velocity
        Rigid.velocity = Vector3.zero;
        ActSpeed = 0;
        //start ledge grabs
        CurrentState = PlayerStates.LedgeGrab;
        StateMachine.ChangeState(GrabLedgeState);
    }

    public void StartCrouch()
    {
        Crouch = true;

        if (ActSpeed > SpeedBeforeSlide)
            SlideSelf();
    }

    public void StopCrouching()
    {
        Crouch = false;
    }

    public void TurnPlayer(Vector3 Dir, float D, float turn, Vector3 FloorDirection)
    {
        //old rotation settings
        float singleStep = (turn * Time.deltaTime);
        /*
        //Rotate the forward vector towards the target direction by one step
        Vector3 newDirection = Vector3.RotateTowards(transform.forward, Dir, singleStep, 0.0f);

        //Calculate a rotation a step closer to the target and applies rotation to this object
        transform.rotation = Quaternion.LookRotation(newDirection);
        */
        //lerp our upwards rotation to stick to the floor
        Vector3 LerpDir = Vector3.Lerp(transform.up, FloorDirection, D * 8f);
        transform.rotation = Quaternion.FromToRotation(transform.up, LerpDir) * transform.rotation;

        //lerp our transform rotation to the direction of movement input
        if (Dir == Vector3.zero)
            Dir = transform.forward;
        Quaternion SlerpRot = Quaternion.LookRotation(Dir, transform.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, SlerpRot, turn * D);
    }
   
    public void SlidePlayer(float Spd, float Magnitude, float D, float Ctrl)
    {
        //move ourself forawrds
        Vector3 MovementDirection = transform.forward;
        //apply speed
        MovementDirection = MovementDirection * Spd * Magnitude;
        //apply Gravity and Y velocity to the movement direction 
        MovementDirection.y = Rigid.velocity.y;
        //lerp to our movement direction based on how much airal control we have
        Vector3 LerpVelocity = Vector3.Lerp(Rigid.velocity, MovementDirection, Ctrl * D);
        //stick to grounds
        LerpVelocity += -transform.up * Stickyness;
        //add rigidbody
        Rigid.velocity = LerpVelocity;
    }

    //this needs to stay here because we pass in values
    public void JumpUp(float Upwards, float Forwards)
    {        
        //reduce our velocity on the y axis so our jump force can be added
        Vector3 VelAmt = Rigid.velocity;
        //clamp velocity
        VelAmt.y = 0;
        float AddAmt = VelAmt.magnitude; //get speed to add to our jump
        AddAmt = Mathf.Clamp(AddAmt, -MaxSpeedBoostOnJump, MaxSpeedBoostOnJump);

        Rigid.velocity = Vector3.zero;
        //add our jump force
        Vector3 ForceAmt = (transform.up * Upwards) + (transform.forward * (Forwards + AddAmt));
        Rigid.AddForce(ForceAmt, ForceMode.Impulse);
        //we are now in the air
        StateMachine.ChangeState(AirState);
    }

    //increase our fov at high speed and reduce it at low speed
    public void HandleFov(float Del)
    {
        //get our velocity magniture
        //float mag = new Vector2(Rigid.velocity.x, Rigid.velocity.z).magnitude;
        //send to cam
        Cam.FovHandle(Del, ActSpeed);
    }

    //slide our character forwards
    public void SlideSelf()
    {
        //reduce our speed
        ActSpeed = SpeedBeforeSlide;

        //find direction
        Vector3 Dir = Rigid.velocity.normalized;
        Dir.y = 0;

        //slide in direction
        Rigid.AddForce(transform.forward * SlideAmt, ForceMode.Impulse);

        //start sliding
        StateMachine.ChangeState(SlideState);
        SlidingTimer = 0;

        //set visuals for slide
        Visual.Slide();
    }

    public float CheckDis(float D)
    {
        if (SpeedCheckTime <= 0)
        {
            SpeedCheckTime = TimeBtwSpeedChecks;
            LastPosition = transform.position;
        }
        else
            SpeedCheckTime -= D;

        float Dis = Vector3.Distance(transform.position, LastPosition);

        if (Dis <= DistanceNeeded)
            return 0f;

        return 1;
    }

    public void Damage()
    {
        //cannot die when we are dead
        if (CurrentState == PlayerStates.Death)
            return;

        //set our animation state
        if(Anim)
            Anim.SetTrigger("Death");

        //set our respawn timer
        RespawnTimer = TimeBtwRespawn;

        //set our state
        CurrentState = PlayerStates.Death;

        StateMachine.ChangeState(DeathState);
        //remove all velocity and set kinematic
        Rigid.velocity = Vector3.zero;
        Rigid.isKinematic = true;
        //remove our speed
        ActSpeed = 0;
    }

    public void RespawnPlayer()
    {
        //respawn the player in our last respawn point
        Vector3 Pos = Vector3.zero;
        if (LastRespawn)
            Pos = LastRespawn.transform.position;
        //reset our position
        transform.position = Pos;
        //turn off kinematic body
        Rigid.isKinematic = false;
        //set on ground again
        StateMachine.ChangeState(IdleState);
    }

    public void CheckPointSet(RespawnPoint NewPoint)
    {
        //set last point as inactive (if there is one
        if(LastRespawn)
            LastRespawn.SetOff();
        //set our new respawn point
        LastRespawn = NewPoint;
    }

    public void AnimationTrigger() => StateMachine.currentState.AnimationFinishTrigger();

    public bool IsCourching() => Crouch;

}
