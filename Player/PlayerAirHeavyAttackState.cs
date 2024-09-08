using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAirHeavyAttackState : PlayerFlyState
{
    public int comboCounter { get; private set; }

    public PlayerAirHeavyAttackState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        AudioManager.instance.PlaySFX(2, null); // attack sound effect

        player.SetZeroVelocity();

        if (player.Cam.enemy != null)
        {
            float distance = Vector3.Distance(player.transform.position, player.Cam.enemy.position);
            if (distance < 3.5f)
            {
                RotateToEnemy();
            }
        }

        comboCounter = 0;
        player.attackDetails.attackLevel = 2;

        player.Anim.SetInteger("ComboCounter", comboCounter);
        player.Anim.SetInteger("AttackLevel", player.attackDetails.attackLevel);

        player.SetAttackVelocity(
            player.attackDetails.defaultHeavyAttackMovement.x,
            player.attackDetails.defaultHeavyAttackMovement.y,
            player.attackDetails.defaultHeavyAttackMovement.z,
            2f);

        stateTimer = .1f;
    }


    public override void Exit()
    {
        base.Exit();
        player.attackDetails.attackLevel = 0;
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer < 0)
        {
            //player.SetZeroVelocity();
        }

        if (triggerCalled)
        {
            stateMachine.ChangeState(player.HoverState);
        }
    }
}
