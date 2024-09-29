using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PlayerAttackComboState : PlayerGroundedState
{
    public int ComboCounter { get; private set; }
    private float comboWindow = .5f;
    private float lastTimeAttackedLight, lastTimeAttackedHeavy;
    public int HeavyComboCounter { get; private set; }
   
    private bool chargingAttackReleased;
    private float chargeTimer;
    private float maxChargeTime = 1f; // Maximum time for charging in seconds
    private int attackLevelCopy, debugComboInt;
    private bool hoverBool;
    public PlayerAttackComboState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        //combo logic
        
        
        ComboCounter = player.Anim.GetInteger("ComboCounter");
        HeavyComboCounter = player.Anim.GetInteger("HeavyComboCounter");

        player.Anim.SetBool("Attack", false);
        player.Anim.SetBool("HeavyAttack", false);

        stateTimer = .8f;

        attackLevelCopy = player.attackDetails.attackLevel;

        switch (attackLevelCopy)
        {
            case 1:
                lastTimeAttackedLight = Time.time;

                if (ComboCounter > player.attackDetails.primaryAttackComboCeiling || 
                    Time.time >= lastTimeAttackedLight + comboWindow)
                {
                    ComboCounter = 0;
                }
                HeavyComboCounter = 0;

                break;
            case 2:
                lastTimeAttackedHeavy = Time.time;
                debugComboInt = HeavyComboCounter;
                if (HeavyComboCounter > player.attackDetails.heavyAttackComboCeiling || 
                    Time.time >= lastTimeAttackedHeavy + comboWindow)
                {
                    Debug.Log($"The condition to reset has been met");
                    HeavyComboCounter = 0;
                    debugComboInt = 0;
                }
                ComboCounter = 0;

                break;
        }

        player.Anim.SetInteger("ComboCounter", ComboCounter);
        player.Anim.SetInteger("HeavyComboCounter", HeavyComboCounter);
    }

    public override void Exit()
    {
        base.Exit();
        switch (attackLevelCopy)
        {
            case 1:
                ComboCounter++;
                break;
            case 2:
                HeavyComboCounter++;
                break;
        }
    }

    public override void Update()
    {
        base.Update();

        if (Input.GetKeyUp(KeyCode.I))
        {
            stateMachine.ChangeState(player.PrimaryAttackState);
        }

        if (Input.GetKeyDown(KeyCode.O))
        {
            stateMachine.ChangeState(player.HeavyAttackState);
        }

        if (Input.GetKeyUp(KeyCode.P) && player.attackDetails.weaponArtCooldown <= 0)
        {
            stateMachine.ChangeState(player.WeaponArtState);
        }

/*        if (Input.GetKeyUp(KeyCode.I) && hoverBool)
        {
            stateMachine.ChangeState(player.PrimaryAirAttackState);
        }*/

        if (triggerCalled)
        {
            stateMachine.ChangeState(player.BattleState);
        }

        if (stateTimer <= 0) {
            stateMachine.ChangeState(player.BattleState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

    }
}
