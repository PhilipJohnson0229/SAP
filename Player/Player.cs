using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEditor.AnimatedValues;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;
using static CameraFlight;
using static UnityEditor.VersionControl.Asset;

public class Player : MonoBehaviour
{
    #region States
    public PlayerStateMachine StateMachine { get; private set; }
    public PlayerIdleState IdleState { get; private set; }
    public PlayerGroundedState GroundedState { get; private set; }
    public PlayerMoveState MoveState { get; private set; }
    public PlayerAirState AirState { get; private set; }
    public PlayerGrabLedgeState GrabLedgeState { get; private set; }
    public PlayerWallRunState WallRunState { get; private set; }
    public PlayerWallJumpState WallJumpState { get; private set; }
    public PlayerDeathState DeathState { get; private set; }
    public PlayerJumpState JumpState { get; private set; }
    public PlayerSlideState SlideState { get; private set; }
    public PlayerBackflipState BackflipState { get; private set; }
    public PlayerLeapForwardState LeapForwardState { get; private set; }
    public PlayerHoverState HoverState { get; private set; }
    public PlayerSoarState SoarState { get; private set; }
    public PlayerPrimaryAttackState PrimaryAttackState { get; private set; }
    public PlayerPrimaryAirAttackState PrimaryAirAttackState { get; private set; }
    public PlayerAirDashState AirDashState { get; private set; }
    public PlayerDashState DashState { get; private set; }
    #endregion

    #region Major Components
    public Animator Anim { get; private set; }
    public CameraLockOn Cam;
    public CameraFlight CamFol;
    public PlayerCollision Coli { get; private set; }
    public PlayerFX fX { get; private set; }
    public PlayerStats Stats { get; private set; }
    public PlayerVisual Visual { get; private set; }
    public Rigidbody Rigid { get; private set; }
    public SkillManager skill { get; private set; }
    public Afterimage_Controller aiController;
    #endregion

    #region Varaibles
    [Header("Physics")]
    public float MaxSpeed; //how fast we run forward
    public float SpeedClamp;//how fast we can possibly be
    [Range(0, 1)]
    public float InAirControl; //how much control you have over your movement direction when in air
    public Transform CamY; //reference to our camera axis
    public float ActSpeed; //how much speed is applied to the rigidbody
    public float Acceleration; //how fast we build speed
    public float Decceleration; //how fast we slow down
    public float DirectionControl = 8; //how much control we have over changing direction
    public float AdjustMentCtrl = 1; //a lerp for how much control we have over our character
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

    [Header("Dash")]
    public float dashDuration;
    public float dashSpeed;
    private float defaultDashSpeed;
    public float dashCooldown;
    public float dashUsageTimer;
    public bool dashed;
    public Vector3 dashDir { get; private set; }

    [Header("Crouching")]
    public float CrouchSpeed = 10; //how fast we move when crouching
    public bool Crouch;  //if we are crouching

    [Header("Sliding")]
    public float SlideAmt; //how far we slide when pressing crouch
    public float SlideSpeedLimit; //how fast we have to be traveling before a crouch will stop
    public float SpeedBeforeSlide; //how fast we are going before we can slide
    public float SlideTime; //how long we can slide for

    [Header("Wall Runs")]
    public float SpeedBeforeWallRun; //how fast we must be before wall running
    public float WallRunTime = 2f; //how long we can run on walls
    public float ActWallRunTime = 0; //how long we are actually on a wall
    public float TimeBeforeWallRun = 0.2f; //how long we have to be in the air before we can wallrun
    public float WallRunUpwardsMovement = 2f; //how much we move up a wall when running on it (make this 0 to just slightly move down a wall we run on
    public float WallRunSpeedAcceleration = 2f; //how quickly we build speed to run up walls
    public Vector3 WallNormal; //direction of the wall
    public bool leapTowardsWall = false;

    [Header("WallGrabbing")]
    public float PullUpTime; //the time it takes to pull onto a ledge
    public float ActPullTm; //the actual time it takes to pull up a ledge
    public Vector3 OrigPos; //the original Position before grabbing a ledge
    public Vector3 LedgePos; //the ledge position to move to

    [Header("Respawn")]
    public float TimeBtwRespawn;
    public float RespawnTimer;
    public RespawnPoint LastRespawn;

    [Header("Wall Impact")]
    public float SpeedLimitBeforeCrash; //how fast we have to be going to crash
    public float StunPushBack;  //how much we are pushed back
    public float StunnedTime; //how long we are stunned for
    private float StunTimer; //the in use stun timer

    [Header("Hovering")]
    public float hoverSpeed = 4.0f; // Default flying speed.
    public float sprintFactor = 2.0f; // How much sprinting affects fly speed.
    public float hoverMaxVerticalAngle = 60f; // Angle to clamp camera vertical movement when flying.

    [Header("Flying")]
    public float FlyingDirectionSpeed = 2f; //how much influence our direction relative to the camera will influence our flying
    public float FlyingRotationSpeed = 6f; //how fast we turn in air overall
    public float FlyingUpDownSpeed = 0.1f; //how fast we rotate up and down
    public float FlyingLeftRightSpeed = 0.1f;  //how fast we rotate left and right
    public float FlyingRollSpeed = 0.1f; //how fast we roll
    public float FlyingAcceleration = 4f; //how much we accelerate to max speed
    public float FlyingDecelleration = 1f; //how quickly we slow down when flying
    public float FlyingSpeed; //our max flying speed
    public float FlyingMinSpeed; //our flying slow down speed
    public float FlyingAdjustmentSpeed; //how quickly our velocity adjusts to the flying speed
    public float FlyingAdjustmentLerp = 0; //the lerp for our adjustment amount

    [Header("Flying Physics")]
    public float FlyingGravityAmt = 2f; //how much gravity will pull us down when flying
    public float GlideGravityAmt = 4f; //how much gravity affects us when just gliding
    public float FlyingGravBuildSpeed = 3f; //how much our gravity is lerped when stopping flying
    public float FlyingVelocityGain = 2f; //how much velocity we gain for flying downwards
    public float FlyingVelocityLoss = 1f; //how much velocity we lose for flying upwards
    public float FlyingLowerLimit = -6f; //how much we fly down before a boost
    public float FlyingUpperLimit = 4f; //how much we fly up before a boost;
    public float GlideTime = 10f; //how long we glide for when not flying before we start to fall

    [Header("Attack details")]
    public Vector3[] attackMovement;
    public float[] attackSpeeds;
    public Vector3[] airAttackMovement;
    public float[] airAttackSpeeds;

    [Header("Visuals")]
    public Transform HipsPos; //where our characters hips are
    public bool MirrorAnim; //if anims should be mirroed
    public float XAnimFloat; //the float for our wing turning
    public float RunTimer; //animation ctrl for running
    public float FlyingTimer; //the time before the animation stops flying

    public int hoverBool; // Animator variable related to flying.
    public bool hover = false;

    public Vector3 movepos, targetDir, DownwardDirection; //where to move to
    public float ActGravAmt; //the actual gravity that is applied to our character
    public float ActionAirTimer; //the air timer counting our current actions performed in air
    public float FlownAdjustmentLerp = 1; //if we have flown this will be reset at 0, and effect turn speed on the ground

    public Text debugTest;
    public bool soar = false;
    public Vector3 lastDirection;
    #endregion

    private void Awake()
    {
        //initialize states
        StateMachine = new PlayerStateMachine();
        IdleState = new PlayerIdleState(this, StateMachine, "Idle");
        MoveState = new PlayerMoveState(this, StateMachine, "Move");
        JumpState = new PlayerJumpState(this, StateMachine, "Jump");
        GrabLedgeState = new PlayerGrabLedgeState(this, StateMachine, "GrabLedge");
        AirState = new PlayerAirState(this, StateMachine, "Jump");
        WallRunState = new PlayerWallRunState(this, StateMachine, "Move");
        WallJumpState = new PlayerWallJumpState(this, StateMachine, "Jump");
        DeathState = new PlayerDeathState(this, StateMachine, "Death");
        SlideState = new PlayerSlideState(this, StateMachine, "Slide");
        BackflipState = new PlayerBackflipState(this, StateMachine, "Backflip");
        LeapForwardState = new PlayerLeapForwardState(this, StateMachine, "Jump");
        HoverState = new PlayerHoverState(this, StateMachine, "Hover");
        SoarState = new PlayerSoarState(this, StateMachine, "Soar");
        PrimaryAttackState = new PlayerPrimaryAttackState(this, StateMachine, "Attack");
        PrimaryAirAttackState = new PlayerPrimaryAirAttackState(this, StateMachine, "AirAttack");
        AirDashState = new PlayerAirDashState(this, StateMachine, "AirDash");
        DashState = new PlayerDashState(this, StateMachine, "Dash");
    }

    // Start is called before the first frame update
    void Start()
    {
        Anim = GetComponentInChildren<Animator>();
        Coli = GetComponent<PlayerCollision>();
        fX = GetComponent<PlayerFX>();
        Rigid = GetComponent<Rigidbody>();
        Stats = GetComponent<PlayerStats>();
        Visual = GetComponent<PlayerVisual>();

        hoverBool = Animator.StringToHash("Fly");
        StateMachine.Initialize(IdleState);
        skill = FindObjectOfType<SkillManager>();
    }

    // Update is called once per frame
    void Update()
    {
        StateMachine.currentState.Update();
        AnimCtrl();
        //CheckForDashInput();
        debugTest.text = "Current State: " + StateMachine.currentState;
    }

    public void AnimCtrl()
    {      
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

    public void SetVelocity(float xVelocity, float yVelocity, float zVelocity, float speed)
    {
        /*if (isKnocked)
            return;*/
        // Get the dash direction based on player's forward vector
        Vector3 offset = new Vector3(xVelocity, yVelocity, zVelocity);

        // Transform the local direction to world space
        Vector3 worldDirection = transform.TransformDirection(offset);

        // Set velocity based on dash direction
        // Apply velocity using AddForce
        Rigid.AddForce(worldDirection.normalized * speed, ForceMode.VelocityChange);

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

        if(StateMachine.currentState == AirState)
        {
            //lerp by a factor of our acceleration
            ActSpeed = Mathf.Lerp(ActSpeed, LerpAmt, D * Accel);
        }
        else if (StateMachine.currentState == SlideState)
        {
            //lerp by a factor of our acceleration
            ActSpeed = Mathf.Lerp(ActSpeed, LerpAmt, D * Accel);
        }
        else
        {
            if(InputMag != 0)
            {
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    ActSpeed = MaxSpeed * 0.6f;
                }
                else
                {
                    ActSpeed = MaxSpeed * 0.3f;
                }
            }
            else
            {
                ActSpeed = 0;
            } 
        }        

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
        if (Dir == Vector3.zero && StateMachine.currentState != SoarState) //if no direction input we are not wall running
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

    //TODO addd this to the beginning of the LedgeGrab state.
    //we use the Coli component to check for the ledge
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

    //increase our fov at high speed and reduce it at low speed
    public void HandleFov(float Del)
    {
        //get our velocity magniture
        //float mag = new Vector2(Rigid.velocity.x, Rigid.velocity.z).magnitude;
        //send to cam
        //Cam.FovHandle(Del, ActSpeed);
        //Cam.SetFOV(120);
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
        if (StateMachine.currentState == DeathState)
            return;

        //set our animation state
        if(Anim)
            Anim.SetTrigger("Death");

        //set our respawn timer
        RespawnTimer = TimeBtwRespawn;

        //remove all velocity and set kinematic
        Rigid.velocity = Vector3.zero;
        Rigid.isKinematic = true;
        //remove our speed
        ActSpeed = 0;

        StateMachine.ChangeState(DeathState);
    }

    public void FixedAnimCtrl(float D) //animations involving a timer
    {
        //setup the xinput animation for tilting our wings left and right
        float LAMT = Input.GetAxis("Horizontal");
        XAnimFloat = Mathf.Lerp(XAnimFloat, LAMT, D * 4f);
        //Anim.SetFloat("XInput", XAnimFloat);
    }

    //stun our character
    public void Stunned(Vector3 PushDirection)
    {
        Debug.Log("Stunned");
        /*if (Anim)
            Anim.SetBool("Stunned", true);*/

        StunTimer = StunnedTime;

        //set physics
        ActSpeed = 0f;
        Rigid.velocity = Vector3.zero;
        Rigid.AddForce(PushDirection * StunPushBack, ForceMode.Impulse);
        DownwardDirection = Vector3.up;
        //CurrentState = PlayerStates.Stunned;
        StateMachine.ChangeState(AirState);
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

    // Set the last player direction of facing.
    public void SetLastDirection(Vector3 direction)
    {
        lastDirection = direction;
    }
}
