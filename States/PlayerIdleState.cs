using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using static Player;

public class PlayerIdleState : PlayerGroundedState
{
    public PlayerIdleState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        /* if (xInput == player.facingDir && player.IsWallDetected())
         {
             return;
         }*/

        //Handle movement
        if (InputMagnitude == 1)
        {
            stateMachine.ChangeState(player.MoveState);
        }

    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

    }

    
}
