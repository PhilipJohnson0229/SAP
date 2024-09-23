using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerPrimaryAttackState : PlayerState
{
   /* public int comboCounter { get; private set; }
    private float comboWindow = .5f;
    private float lastTimeAttacked;*/

    public PlayerPrimaryAttackState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player.SetZeroVelocity();

        if (player.Cam.enemy != null)
        {
            float distance = Vector3.Distance(player.transform.position, player.Cam.enemy.position);
            if (distance < 3.5f)
            {
                RotateToEnemy();
            }
        }


        player.attackDetails.attackLevel = 1;

        player.Anim.SetInteger("AttackLevel", player.attackDetails.attackLevel);
    }


    public override void Exit()
    {
        base.Exit();
        //player.StartCoroutine("BusyFor", .15f);
        /*comboCounter++;
        lastTimeAttacked = Time.time;*/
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
            stateMachine.ChangeState(player.PlayerAttackComboState);
        }

        //if the current animation is at its full length and we havent transition
        //then go to the next state

        if ((CheckAnimName() && stateInfo.normalizedTime > 1)) 
        {
            stateMachine.ChangeState(player.PlayerAttackComboState);
        }
    }

    public bool CheckAnimName()
    {
        if(stateInfo.IsName("Primary Attack 1"))
        {
            Debug.Log("Yes this is the Primary Attack 1 state");
            return true;
        }
        else if (stateInfo.IsName("Primary Attack 2"))
        {
            return true;
        }
        else if (stateInfo.IsName("Primary Attack 3"))
        {
            return true;
        }
        else if (stateInfo.IsName("Primary Attack 4"))
        {
            return true;
        }
        return false;
    }
}
