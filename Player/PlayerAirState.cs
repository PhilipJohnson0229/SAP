using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAirState : PlayerState
{
    public float thresholdHeight = 30;
    float distanceToGround = 0;
    RaycastHit groundHit;
    public PlayerAirState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        //deal with the multiple camers
        player.Cam.transform.parent = null;
        player.Cam.gameObject.SetActive(true);
        player.CamFol.gameObject.SetActive(false);

        if (player.Crouch)
            player.StopCrouching(); //cannot crouch in airosh

        //remove any extra downwards momentum
        if(!player.dashed)
        {
            Vector3 VelAmt = new Vector3(player.Rigid.velocity.x, 0, player.Rigid.velocity.z);
            player.Rigid.velocity = VelAmt;
        }
        

        player.OnGroundTimer = 0; //remove the on ground timer
        //player.Rigid.useGravity = true;
        player.gravity.useGravity = true;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        player.Visual.WindAudioSetting(Del * 6, .2f);
        //check for ledge grabs
        if (player.Rigid.velocity.y < 4)
        {
            if (xInput != 0 || yInput != 0)
            {
                Vector3 LedgePos = player.Coli.CheckLedges(player.transform.forward, Vector3.up);
                if (LedgePos != Vector3.zero)
                {
                    player.LedgeGrab(LedgePos);
                }
            }
        }

        //Check if there is a wall to run on
        Vector3 Wall = player.CheckWalls(MoveDir);

        //we are on the wall
        if (Wall != Vector3.zero)
        {
            if (player.InAirTimer > player.TimeBeforeWallRun)
            {
                //we will enter the wall state from here
                stateMachine.ChangeState(player.WallRunState);
                return;

            }
        }

        //check for the ground 
        Vector3 Grounded = player.Coli.CheckFloor(-Vector3.up);

        //we are on the ground (and have been in the air for a short time, to prevent multiple jump glitched
        if (Grounded != Vector3.zero && player.InAirTimer > 0.25f)
        {
            //we need to enter the idle state from here
            //player.SetOnGround();
            if(player.flightDetials.isFreeFalling)
            {
                player.SetZeroVelocity();
                player.playerStats.TakeDamage(2000);
                return;
            }
            else if(player.flightDetials.injuryProne && !player.flightDetials.isFreeFalling)
            {
                player.flightDetials.injuryProne = false;
                player.playerStats.TakeDamage(20);
                player.SetZeroVelocity();
                return;
            }
            else
            {
                player.Visual.Landing();
                stateMachine.ChangeState(player.IdleState);
                return;
            }
            
        }

        if (Input.GetButtonUp(hoverButton))
        {
            stateMachine.ChangeState(player.HoverState);
        }

        if (Input.GetKeyUp(KeyCode.H) && player.fallingDashCount == 0/*&& SkillManager.instance.dash.CanUseSkill()*/)
        {
            stateMachine.ChangeState(player.FallingDashState);
        }

        if (Input.GetKeyUp(KeyCode.I))
        {
            stateMachine.ChangeState(player.PlayerFallingPrimaryAttackState);
        }

        if (Input.GetKeyUp(KeyCode.O))
        {
            stateMachine.ChangeState(player.PlayerFallingHeavyAttackState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        //tick our Air timer
        if (player.InAirTimer < 10)
            player.InAirTimer += Del;
        //if we can hold jump
        if (player.InAirTimer < player.JumpHoldTime)
        {
            //if jump is held
            if (Input.GetButton("Jump"))
                player.Rigid.velocity += player.transform.up * player.JumpHoldAmt;
        }

        //lerp speed
        float TargetSpd = player.MaxSpeed;
        InputMagnitude = InputMagnitude * player.InAirControl;
        //check we are not moving against a walls
        if (player.ActSpeed >= player.SpeedNeededToCheck)
        {
            //get distance
            float DistanceCheck = player.CheckDis(Del);
            //multiply the speed by distance
            TargetSpd = TargetSpd * DistanceCheck;
        }

        //turn our player with the in air modifier
        if (!player.dashed)
        {
            //Move our speed Slowly
            player.LerpSpeed(InputMagnitude, Del, TargetSpd, 0);
            //move player
            InAirMovement(MoveDir, InputMagnitude, Del, player.InAirControl);
            TurnPlayer(MoveDir, Del, player.TurnSpeedInAir, Vector3.up);
        }

        
        if (Physics.Raycast(player.transform.position, Vector3.down, out groundHit))
        {
            distanceToGround = groundHit.distance;

            //Debug.Log(distanceToGround);
            // If the distance to the ground exceeds the free fall threshold, transition to free falling state
            if(distanceToGround > 15)
            {
                player.fallingDashCount = 1;
            }
            if ((distanceToGround > thresholdHeight) && player.InAirTimer > 1.5f)
            {
                stateMachine.ChangeState(player.FreeFallingState);
            }else if (distanceToGround > (thresholdHeight * 0.25f) && player.InAirTimer > 1f)
            {
                player.flightDetials.injuryProne = true;
            }
        }
    }

    public void InAirMovement(Vector3 Dir, float InputAmt, float D, float Ctrl) //direction to move, input of axis, delta, control over velocity
    {
        //find the direction to move in, based on the direction inputs
        Vector3 MovementDirection = Dir * InputAmt;
        MovementDirection = MovementDirection.normalized;
        //if we are no longer pressing and input, carryon moving in the last direction we were set to move in
        if (Dir == Vector3.zero)
            MovementDirection = player.transform.forward;

        MovementDirection = MovementDirection * player.ActSpeed;

        //apply Gravity and Y velocity to the movement direction 
        MovementDirection.y = player.Rigid.velocity.y;

        //better jumping
        if (MovementDirection.y < 0)
            MovementDirection.y += Physics.gravity.y * (player.fallMultiplier - 1) * D;
        else if (MovementDirection.y > 0)
            MovementDirection.y -= Physics.gravity.y * (player.lowJumpMultiplier - 1) * D;

        float AdjustCtrl = Ctrl;
        //lerp to our movement direction based on how much airal control we have
        Vector3 LerpVelocity = Vector3.Lerp(player.Rigid.velocity, MovementDirection, AdjustCtrl * D);
        //set velocity
        player.Rigid.velocity = LerpVelocity;
    }

    bool IsFreeFallingConditionMet()
    {
        // Implement conditions to enter free fall state from air state
        // For example, if player is above a certain height and velocity is increasing
        return player.transform.position.y > thresholdHeight && player.Rigid.velocity.y < 0;
    }
}

