using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBattleState : PlayerGroundedState
{
    public PlayerBattleState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.soar = false;
        player.isCharging = false;
        //player.chargeAttackReleased = false;
        player.Rigid.velocity = Vector3.zero;
        player.Coli.Col.material.dynamicFriction = 1f;
        player.fallingDashCount = 0;

        stateTimer = 3f;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        //Handle movement
        if (InputMagnitude == 1)
        {
            stateMachine.ChangeState(player.MoveState);
        }

        if(stateTimer <= 0)
        {
            stateMachine.ChangeState(player.IdleState);
        }

        if (Input.GetKeyUp(KeyCode.I))
        {
            stateMachine.ChangeState(player.PrimaryAttackState);
        }

        if (Input.GetKeyDown(KeyCode.O))
        {
            stateMachine.ChangeState(player.HeavyAttackState);
        }

        if (Input.GetKeyUp(KeyCode.P) && player.weaponArtCooldown <= 0)
        {
            stateMachine.ChangeState(player.WeaponArtState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

    }


}
