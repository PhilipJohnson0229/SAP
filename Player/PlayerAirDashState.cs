using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAirDashState : PlayerFlyState
{
    public PlayerAirDashState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.Rigid.velocity = Vector3.zero;
        //player.skill.dash.CloneOnDash();
        stateTimer = player.dashDuration;
        player.dashUsageTimer = player.dashCooldown;
        timeSinceLastDash = 0;
        player.Stats.MakeInvincible(true);

    }

    public override void Exit()
    {
        base.Exit();
        timeSinceLastDash = Time.time;
        player.Stats.MakeInvincible(false);
        player.dashed = true;
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer < 0)
        {
            stateMachine.ChangeState(player.HoverState);
        }

        //the after image controller you we just made
        player.Visual.SpawnAfterimage();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        // Apply velocity using AddForce
        if (stateTimer > 0)
        {
            player.Rigid.AddForce(player.transform.forward * player.dashSpeed, ForceMode.VelocityChange);
        }
    }
}
