using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFlyState : PlayerState
{
    public PlayerFlyState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.InAirTimer = 0;
        player.flightDetials.isFreeFalling = false;
        player.flightDetials.injuryProne = false;
        player.flightDetials.hover = true;
    }

    public override void Exit()
    {
        base.Exit();
        player.flightDetials.hover = false;
    }

    public override void Update()
    {
        base.Update();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
