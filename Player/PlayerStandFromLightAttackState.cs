using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStandFromLightAttackState : PlayerState
{
    public PlayerStandFromLightAttackState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        //AudioManager.instance.PlaySFX(2, null); // attack sound effect

        if (player.Cam.enemy != null)
        {
            float distance = Vector3.Distance(player.transform.position, player.Cam.enemy.position);
            if (distance < 3.5f)
            {
                RotateToEnemy();
            }
        }

        player.SetZeroVelocity();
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
            stateMachine.ChangeState(player.BattleState);
        }
    }

}
