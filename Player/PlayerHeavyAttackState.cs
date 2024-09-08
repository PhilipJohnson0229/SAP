using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHeavyAttackState : PlayerState
{
    public int comboCounter { get; private set; }
    public int HeavyComboCounter { get; private set; }
    private float comboWindow = .5f;
    private float lastTimeAttacked;
    private bool chargingAttackReleased;
    private float chargeTimer;
    private float maxChargeTime = 1f; // Maximum time for charging in seconds

    public PlayerHeavyAttackState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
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

        comboCounter = 0;

        if (HeavyComboCounter > 1 || Time.time >= lastTimeAttacked + comboWindow)
            HeavyComboCounter = 0;
        player.attackDetails.attackLevel = 2;

        player.Anim.SetInteger("ComboCounter", comboCounter);
        player.Anim.SetInteger("HeavyComboCounter", HeavyComboCounter);
        player.Anim.SetInteger("AttackLevel", player.attackDetails.attackLevel);
        
        player.SetZeroVelocity();

        player.SetAttackVelocity(
            player.attackDetails.defaultHeavyAttackMovement.x,
            player.attackDetails.defaultHeavyAttackMovement.y,
            player.attackDetails.defaultHeavyAttackMovement.z,
            2f);

        stateTimer = .4f;
    
        player.attackDetails.heavyAttackCooldown = 0.2f;
    }


    public override void Exit()
    {
        base.Exit();

        HeavyComboCounter++;
        lastTimeAttacked = Time.time;
     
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
