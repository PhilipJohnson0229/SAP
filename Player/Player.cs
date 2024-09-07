using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class Player : Entity
{
    #region States
    public PlayerStateMachine StateMachine { get; private set; }
    public PlayerIdleState IdleState { get; private set; }
    public PlayerBattleState BattleState { get; private set; }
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
    public PlayerAirPrimaryAttackState PrimaryAirAttackState { get; private set; }
    public PlayerAirDashState AirDashState { get; private set; }
    public PlayerDashState DashState { get; private set; }
    public PlayerFallingDashState FallingDashState { get; private set; }
    public PlayerDamageState DamageState { get; private set; }
    public PlayerHeavyAttackState HeavyAttackState { get; private set; }
    public PlayerWeaponArtState WeaponArtState { get; private set; }
    public PlayerAirHeavyAttackState AirHeavyAttackState { get; private set; }
    public PlayerAirWeaponArtState AirWeaponArtState { get; private set; }
    public PlayerFreeFallingState FreeFallingState { get; private set; }
    public PlayerCounterAttackState CounterAttackState { get; private set; }
    public PlayerRunningPrimaryAttackState PlayerRunningPrimaryAttackState { get; private set; }
    public PlayerRunningHeavyAttackState PlayerRunningHeavyAttackState { get; private set; }
    public PlayerFallingPrimaryAttackState PlayerFallingPrimaryAttackState { get; private set; }
    public PlayerFallingHeavyAttackState PlayerFallingHeavyAttackState { get; private set; }
    public PlayerAirLaunchState PlayerAirLaunchState { get; private set; }
    #endregion

    #region Major Components
    public PlayerCollision Coli { get; private set; }
    public PlayerFX fX { get; private set; }
    public PlayerVisual Visual { get; private set; }
    public PlayerStats playerStats { get; private set; }
    public SkillManager Skill { get; private set; }
    public CameraLockOn Cam;
    public CameraFlight CamFol;
    #endregion

    #region Varaibles
    [Space]
    [Header("Physics")]
    public float MaxSpeed; //how fast we run forward
    public float SpeedClamp; //how fast we can possibly be
    [Range(0, 1)] public float InAirControl; //how much control you have over your movement direction when in air
    public Transform CamY; //reference to our camera axis
    public float ActSpeed; //how much speed is applied to the rigidbody
    public bool isSprinting;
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

    [Header("Attack details")]
    public Vector3[] primaryAttackMovements;
    public Vector3[] primaryAirAttackMovement;
    public Vector3 defaultHeavyAttackMovement;
    public Vector3 defaultWeaponArtMovement;
    public int attackLevel;
    public float[] primaryAttackSpeeds;
    public float[] primaryAirAttackSpeeds;
    public float counterAttackDuration = .2f;
    public float weaponArtCooldown = 2f;
    public float heavyAttackCooldown = 0.5f;
    public bool isCharging;
    public bool chargeAttackReleased;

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
    public Vector3 fallingDashOffset;
    public float dashCooldown;
    public float dashUsageTimer;
    public bool dashed;
    public int fallingDashCount;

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
    public float StunTimer; //the in use stun timer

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
    public bool isFreeFalling;
    public bool injuryProne;

    [Header("Visuals")]
    public Transform HipsPos; //where our characters hips are
    public bool MirrorAnim; //if anims should be mirroed
    public float XAnimFloat; //the float for our wing turning
    public float RunTimer; //animation ctrl for running
    public float FlyingTimer; //the time before the animation stops flying
    public ParticleSystem windEffet;


    public int hoverBool; // Animator variable related to flying.
    public bool hover = false;

    public Vector3 movepos, targetDir, DownwardDirection; //where to move to
    public float ActGravAmt; //the actual gravity that is applied to our character
    public float ActionAirTimer; //the air timer counting our current actions performed in air
    public float FlownAdjustmentLerp = 1; //if we have flown this will be reset at 0, and effect turn speed on the ground
    public PlayerRootmotionController rmController { get; private set; }

    public Text debugTest;
    public bool soar = false;
    public Vector3 lastDirection;
    #endregion

    protected override void Awake()
    {
        base.Awake();
        //initialize states
        StateMachine = new PlayerStateMachine();
        AirState = new PlayerAirState(this, StateMachine, "Jump");
        DashState = new PlayerDashState(this, StateMachine, "Dash");
        IdleState = new PlayerIdleState(this, StateMachine, "Idle");
        MoveState = new PlayerMoveState(this, StateMachine, "Move");
        JumpState = new PlayerJumpState(this, StateMachine, "Jump");
        SoarState = new PlayerSoarState(this, StateMachine, "Soar");
        DeathState = new PlayerDeathState(this, StateMachine, "Death");
        SlideState = new PlayerSlideState(this, StateMachine, "Slide");
        HoverState = new PlayerHoverState(this, StateMachine, "Hover");
        DamageState = new PlayerDamageState(this, StateMachine, "Damage");
        WallRunState = new PlayerWallRunState(this, StateMachine, "Move");
        BattleState = new PlayerBattleState(this, StateMachine, "Battle");
        WallJumpState = new PlayerWallJumpState(this, StateMachine, "Jump");
        AirDashState = new PlayerAirDashState(this, StateMachine, "AirDash");
        BackflipState = new PlayerBackflipState(this, StateMachine, "Backflip");
        WeaponArtState = new PlayerWeaponArtState(this, StateMachine, "Attack");
        LeapForwardState = new PlayerLeapForwardState(this, StateMachine, "Jump");
        FallingDashState = new PlayerFallingDashState(this, StateMachine, "Jump");
        GrabLedgeState = new PlayerGrabLedgeState(this, StateMachine, "GrabLedge");
        PlayerAirLaunchState = new PlayerAirLaunchState(this, StateMachine, "Launch");
        FreeFallingState = new PlayerFreeFallingState(this, StateMachine, "FreeFall");
        PrimaryAttackState = new PlayerPrimaryAttackState(this, StateMachine, "Attack");
        HeavyAttackState = new PlayerHeavyAttackState(this, StateMachine, "HeavyAttack");
        AirWeaponArtState = new PlayerAirWeaponArtState(this, StateMachine, "AirAttack");
        CounterAttackState = new PlayerCounterAttackState(this, StateMachine, "Counter");
        AirHeavyAttackState = new PlayerAirHeavyAttackState(this, StateMachine, "AirAttack");
        PrimaryAirAttackState = new PlayerAirPrimaryAttackState(this, StateMachine, "AirAttack");
        PlayerRunningPrimaryAttackState = new PlayerRunningPrimaryAttackState(this, StateMachine, "RunningAttack");
        PlayerFallingPrimaryAttackState = new PlayerFallingPrimaryAttackState(this, StateMachine, "FallingAttack");
        PlayerRunningHeavyAttackState = new PlayerRunningHeavyAttackState(this, StateMachine, "RunningHeavyAttack");
        PlayerFallingHeavyAttackState = new PlayerFallingHeavyAttackState(this, StateMachine, "FallingHeavyAttack");
    }

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();

        Coli = GetComponent<PlayerCollision>();
        fX = GetComponent<PlayerFX>();
        Visual = GetComponent<PlayerVisual>();
        playerStats = GetComponent<PlayerStats>();
        hoverBool = Animator.StringToHash("Fly");
        StateMachine.Initialize(IdleState);
        playerStats.damageState = DamageState;
        Skill = FindObjectOfType<SkillManager>();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        PlayerAnimControl();
        debugTest.text = "Current State: " + StateMachine.currentState;

        if (!PlayerManager.instance.canMove)
            return;

        StateMachine.currentState.Update();
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();

        if (!IsGroundDetected())
        {
            gravity.Tick();
        }

        if (!PlayerManager.instance.canMove)
            return;

        playerStats.TickVelocity();

        StateMachine.currentState.FixedUpdate();
    }

    public void PlayerAnimControl()
    {      
        Anim.SetBool("Crouching", Crouch);

        Vector3 Vel = transform.InverseTransformDirection(Rigid.velocity);
        Anim.SetFloat("XVelocity", Vel.x);
        Anim.SetFloat("ZVelocity", Vel.z);
        Anim.SetFloat("YVelocity", Rigid.velocity.y);
        Anim.SetFloat("Speed", ActSpeed);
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
                    isSprinting = true;
                }
                else
                {
                    ActSpeed = MaxSpeed * 0.3f;
                    isSprinting = false;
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

    public void FixedAnimCtrl(float D) //animations involving a timer
    {
        //setup the xinput animation for tilting our wings left and right
        float LAMT = Input.GetAxis("Horizontal");
        XAnimFloat = Mathf.Lerp(XAnimFloat, LAMT, D * 4f);
        Anim.SetFloat("XInput", XAnimFloat);
    }

    public void CheckPointSet(RespawnPoint NewPoint)
    {
        //set last point as inactive (if there is one
        if(LastRespawn)
            LastRespawn.SetOff();
        //set our new respawn point
        LastRespawn = NewPoint;
    }

    protected override void SetupZeroKnockbackDir()
    {
        knockbackDir = new Vector3(0, 0,0);
    }

    public void AnimationTrigger() => StateMachine.currentState.AnimationFinishTrigger();

    // Set the last player direction of facing.
    public void SetLastDirection(Vector3 direction)
    {
        lastDirection = direction;
    }
}
