using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAirLaunchState : PlayerFlyState
{
    public PlayerAirLaunchState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        stateTimer = player.dashDuration;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (triggerCalled)
        {
            stateMachine.ChangeState(player.AirState);
        }

        //the after image controller you we just made
        //player.Visual.SpawnAfterimage();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        // Apply velocity using AddForce
        player.Rigid.AddForce(player.transform.forward * player.Rigid.velocity.magnitude, ForceMode.Acceleration);
    }
}
