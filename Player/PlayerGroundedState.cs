using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGroundedState : PlayerState
{
    public PlayerGroundedState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        //player.Cam.SetFOV(100);
        player.ActWallRunTime = 0; //we are on the ground again, our wall run timer is reset
        player.InAirTimer = 0; //remove the in air timer
        player.leapTowardsWall = false;
        //create landing fx 

        player.flightDetials.soar = false;
        player.Cam.transform.parent = null;
        player.Cam.gameObject.SetActive(true);
        player.CamFol.transform.parent = player.transform;
        player.CamFol.transform.localPosition = new Vector3(0, 0, 0);
        player.CamFol.transform.localRotation = Quaternion.identity;
        player.CamFol.gameObject.SetActive(false);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        player.Visual.WindAudioSetting(Del * 20, 0f);

        if (Input.GetButtonDown("Jump"))
        {
            //jump upwards
            if (player.Crouch)
            {
                //backflip
                player.Anim.SetTrigger("Backflip");
                stateMachine.ChangeState(player.BackflipState);
            }
            else
            {
                //normal jump
                stateMachine.ChangeState(player.JumpState);
            }
        }

        if (Input.GetKeyUp(KeyCode.H) && !player.dashed/*&& SkillManager.instance.dash.CanUseSkill()*/)
        {
            stateMachine.ChangeState(player.DashState);
        }

        if (player.attackDetails.weaponArtCooldown > 0)
        {
            player.attackDetails.weaponArtCooldown -= Time.deltaTime;
        }

        if(player.attackDetails.heavyAttackCooldown > 0)
        {
            player.attackDetails.heavyAttackCooldown -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            stateMachine.ChangeState(player.CounterAttackState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        //tick our ground timer
        if (player.OnGroundTimer < 10)
            player.OnGroundTimer += Del;

        //check for the ground 
        Grounded = player.Coli.CheckFloor(-Vector3.up);

        //we are in the air
        if (Grounded == Vector3.zero)
        {
            if (player.InAirTimer > 0.05f)
            {
                stateMachine.ChangeState(player.AirState);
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

        TurnPlayer(MoveDir, Del, player.TurnSpeed, GroundDir);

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
}
