using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRunningPrimaryAttackState : PlayerState
{
    public int comboCounter { get; private set; }
    private float comboWindow = .5f;
    private float lastTimeAttacked;

    public PlayerRunningPrimaryAttackState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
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

        if (comboCounter > 3 || Time.time >= lastTimeAttacked + comboWindow)
            comboCounter = 0;

        player.attackDetails.attackLevel = 1;

        player.Anim.SetInteger("ComboCounter", comboCounter);
        player.Anim.SetInteger("AttackLevel", player.attackDetails.attackLevel);

        player.SetAttackVelocity(
            player.attackDetails.primaryAttackMovements[comboCounter].x,
            player.attackDetails.primaryAttackMovements[comboCounter].y,
            player.attackDetails.primaryAttackMovements[comboCounter].z,
            player.attackDetails.primaryAttackSpeeds[comboCounter]);

        stateTimer = .3f;

        /*player.Anim.applyRootMotion = true;
        player.rmController.enabled = true;*/
    }


    public override void Exit()
    {
        base.Exit();
        //player.StartCoroutine("BusyFor", .15f);
        comboCounter++;
        lastTimeAttacked = Time.time;


        /*player.Anim.applyRootMotion = false;
        player.rmController.enabled = false;*/
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer < 0)
        {
            player.SetZeroVelocity();
        }

        if (triggerCalled)
        {
            stateMachine.ChangeState(player.BattleState);
        }
    }
}
