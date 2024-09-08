using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCounterAttackState : PlayerState
{
    //private bool canCreateClone;

    public PlayerCounterAttackState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        //canCreateClone = true;
        stateTimer = player.attackDetails.counterAttackDuration;
        player.Anim.SetBool("SuccessfulCounterAttack", false);
    }

    public override void Exit()
    {
        base.Exit();


    }

    public override void Update()
    {
        base.Update();

        player.SetZeroVelocity();

        //We will capture all colliders in one frame that are within the sphere
        Collider[] colliders = Physics.OverlapSphere(player.attackCheck.position, player.attackCheckRadius);

        foreach (var hit in colliders)
        {

            if (hit.GetComponent<Arrow_Controller>() != null)
            {
                hit.GetComponent<Arrow_Controller>().FlipArrow();
                SuccesfulCounterAttack();
            }


            if (hit.GetComponent<Enemy>() != null)
            {
                if (hit.GetComponent<Enemy>().CanBeStunned())
                {
                    SuccesfulCounterAttack();

                    player.Skill.parry.UseSkill(); // goint to use to restore health on parry
                }
            }
        }

        if (stateTimer < 0 || triggerCalled)
        {
            player.Anim.SetBool("SuccessfulCounterAttack", false);
            stateMachine.ChangeState(player.IdleState);
            //Debug.Log("Trying to go back to idle");
        }


    }

    private void SuccesfulCounterAttack()
    {
        stateTimer = 3; // any value bigger than 1
        player.Anim.SetBool("SuccessfulCounterAttack", true);
    }
}
