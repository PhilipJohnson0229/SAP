using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerGroundedState : PlayerState
{
    public PlayerGroundedState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.Cam.SetFOV(100);
        player.ActWallRunTime = 0; //we are on the ground again, our wall run timer is reset
        player.InAirTimer = 0; //remove the in air timer
        player.CurrentState = Player.PlayerStates.Grounded;
        player.leapTowardsWall = false;
        //create landing fx 
        player.Visual.Landing();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (Input.GetButtonDown("Jump"))
        {
            //jump upwards
            if (player.IsCourching())
            {
                //backflip
                player.Anim.SetTrigger("Backflip");
                stateMachine.ChangeState(player.BackflipState);
                //player.JumpUp(player.BackFlipHeight, -player.BackFlipBackwards);

                return;
            }
            else
            {
                //normal jump
                stateMachine.ChangeState(player.JumpState);
                //player.JumpUp(player.JumpHeight, 0);

                return;
            }
        }

        /* 
         if (Input.GetKeyUp(KeyCode.K))
         {
             stateMachine.ChangeState(player.primaryAttackState);
         }*/
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        //tick our ground timer
        if (player.OnGroundTimer < 10)
            player.OnGroundTimer += Del;

        //check for the ground 
        Vector3 Grounded = player.Coli.CheckFloor(-Vector3.up);

        //we are in the air
        if (Grounded == Vector3.zero)
        {
            if (player.InAirTimer > 0.05f)
            {
                //right here we need to enter the InAirState and put the
                //logic of this method into our enter method of the state
                stateMachine.ChangeState(player.AirState);
                return;
            }
            else
            {
                player.InAirTimer += Del;
            }
        }
        else
            player.InAirTimer = 0;

        //get the amount of speed, based on if we press forwards or backwards
        float TargetSpd = player.MaxSpeed;
        float SlopeAmt = 0;

        //if we are crouching our target speed is our crouch speed
        if (player.Crouch)
            TargetSpd = player.CrouchSpeed;

        //we are running up a hill
        if (player.Rigid.velocity.y > player.MinSlopeAmt)
        {
            if (player.ActSpeed > 7)
            {
                float LossAmt = player.Rigid.velocity.y / player.MaxSlopeAmt;
                float SpeedLoss = Mathf.Lerp(0, player.SlopeSpeedLoss, LossAmt);
                SlopeAmt = -SpeedLoss;
            }
        }
        else if (player.Rigid.velocity.y < -player.MinSlopeAmt) //we are running down a hill
        {
            float GainAmt = -player.Rigid.velocity.y / -player.MaxSlopeAmt;
            GainAmt = GainAmt * -1;
            float SpeedGain = Mathf.Lerp(0, player.SlopeSpeedGain, GainAmt);
            SlopeAmt = SpeedGain;
        }

        //check we are not moving against a walls
        if (player.ActSpeed >= player.SpeedNeededToCheck)
        {
            //get distance
            float DistanceCheck = player.CheckDis(Del);
            //multiply the speed by distance
            TargetSpd = TargetSpd * DistanceCheck;
        }

        //accelerate speed
        player.LerpSpeed(InputMagnitude, Del, TargetSpd, SlopeAmt);
        //lerp our adjustment control
        float Ctrl = player.DirectionControl;
        if (player.AdjustMentCtrl < 1)
        {
            Ctrl = Ctrl * player.AdjustMentCtrl;
            player.AdjustMentCtrl += Del;
        }

        //get ground direction
        Vector3 GroundDir = Grounded;
        //move and turn player
        MovePlayer(MoveDir, InputMagnitude, Del, Ctrl);

        player.TurnPlayer(MoveDir, Del, player.TurnSpeed, GroundDir);

        //check for crouching 
        if (Input.GetButton("Crouching"))
        {
            //start crouching
            if (!player.Crouch)
            {
                player.StartCrouch();
            }
        }
        else if (player.Crouch)
        {
            //stand up
            player.StopCrouching();
        }
    }

    public void MovePlayer(Vector3 Dir, float InputAmt, float D, float Ctrl) //direction to move, input of axis, delta, control over velocity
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

        float AdjustCtrl = Ctrl;
        //lerp to our movement direction based on how much airal control we have
        Vector3 LerpVelocity = Vector3.Lerp(player.Rigid.velocity, MovementDirection, AdjustCtrl * D);
        //stick to grounds
        LerpVelocity += -player.transform.up * player.Stickyness;
        //set velocity
        player.Rigid.velocity = LerpVelocity;
    }
}
