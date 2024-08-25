using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFallingHeavyAttackState : PlayerState
{
    public PlayerFallingHeavyAttackState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        AudioManager.instance.PlaySFX(2, null); // attack sound effect

        if (player.Cam.enemy != null)
        {
            float distance = Vector3.Distance(player.transform.position, player.Cam.enemy.position);
            if (distance < 3.5f)
            {
                RotateToEnemy();
            }
        }

        stateTimer = .4f;
        player.heavyAttackCooldown = 0.2f;
    }


    public override void Exit()
    {
        base.Exit();
        player.isCharging = false;
    }

    public override void Update()
    {
        base.Update();

        Vector3 Grounded = player.Coli.CheckFloor(-Vector3.up);

        if (Grounded != Vector3.zero)
        {
            stateMachine.ChangeState(player.BattleState);
            Debug.Log("We were falling and attakicking but now we've landed");
        }
    }
}
