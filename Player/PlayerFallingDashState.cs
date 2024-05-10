using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFallingDashState : PlayerAirState
{
    public PlayerFallingDashState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        //player.Rigid.velocity = new Vector3(0, player.Rigid.velocity.y, 0);
        stateTimer = player.dashDuration;
        player.dashUsageTimer = player.dashCooldown;
        player.gravity.gravityScale = 2f;
        timeSinceLastDash = 0;
        player.Stats.MakeInvincible(true);
        player.fallingDashCount = 1;
    }

    public override void Exit()
    {
        base.Exit();
        player.dashed = true;
        timeSinceLastDash = Time.time;
        player.Stats.MakeInvincible(false);
        player.gravity.gravityScale = 1f;
        player.InAirTimer = 0;
    }

    public override void Update()
    {
        base.Update();
        player.Visual.SpawnAfterimage();

       

        //check for the ground 
        Vector3 Grounded = player.Coli.CheckFloor(-Vector3.up);

        //we are on the ground (and have been in the air for a short time, to prevent multiple jump glitched
        if (Grounded != Vector3.zero && stateTimer > 0)
        {
            //we need to enter the idle state from here
            player.Visual.Landing();
            stateMachine.ChangeState(player.IdleState);
        }
        
        if (stateTimer <= 0 && Grounded == Vector3.zero)
        {
            stateMachine.ChangeState(player.AirState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        player.InAirTimer += Del;

        TurnPlayer(MoveDir, Del, player.TurnSpeed * 2.5f, Vector3.up);

        // Apply velocity using AddForce
        if (stateTimer > 0)
        {
            player.Rigid.AddForce((MoveDir + player.fallingDashOffset) * 1.5f, ForceMode.VelocityChange);
        }
    }
}
