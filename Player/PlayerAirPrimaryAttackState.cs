using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAirPrimaryAttackState : PlayerFlyState
{
    public int comboCounter { get; private set; }
    private float comboWindow = .4f;
    private float lastTimeAttacked;

    public PlayerAirPrimaryAttackState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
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

        if (comboCounter > 2 || Time.time >= lastTimeAttacked + comboWindow)
            comboCounter = 0;
        player.attackLevel = 1;

        player.Anim.SetInteger("ComboCounter", comboCounter);
        player.Anim.SetInteger("AttackLevel", player.attackLevel);

        player.SetAttackVelocity(
            player.primaryAirAttackMovement[comboCounter].x,
            player.primaryAirAttackMovement[comboCounter].y,
            player.primaryAirAttackMovement[comboCounter].z,
            player.primaryAirAttackSpeeds[comboCounter]);

        stateTimer = .1f;
    }

    public override void Exit()
    {
        base.Exit();
        //player.StartCoroutine("BusyFor", .15f);
        comboCounter++;
        lastTimeAttacked = Time.time;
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
