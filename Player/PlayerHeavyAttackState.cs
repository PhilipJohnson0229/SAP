using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHeavyAttackState : PlayerState
{
    public PlayerHeavyAttackState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        if (player.Cam.enemy != null)
        {
            float distance = Vector3.Distance(player.transform.position, player.Cam.enemy.position);
            if (distance < 3.5f)
            {
                RotateToEnemy();
            }
        }


        player.attackDetails.attackLevel = 2;
        player.Anim.SetInteger("AttackLevel", player.attackDetails.attackLevel);
        
    
        player.attackDetails.heavyAttackCooldown = 0.2f;
    }


    public override void Exit()
    {
        base.Exit();

        /*HeavyComboCounter++;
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
        if (stateInfo.IsName("Heavy Attack 1"))
        {
            Debug.Log("Yes this is the Primary Attack 1 state");
            return true;
        }
        else if (stateInfo.IsName("Heavy Attack 2"))
        {
            return true;
        }
        
        return false;
    }
}
