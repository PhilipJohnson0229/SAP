using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonBattleState : EnemyState
{
    private Transform player;
    private Enemy_Skeleton enemy;
    private int moveDir;
    public SkeletonBattleState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Skeleton _enemy) : base(stateMachine, enemyBase, animBoolName)
    {
        enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;

        if (player.GetComponent<PlayerStats>().isDead)
            stateMachine.ChangeState(enemy.skeletonMoveState);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (enemy.IsPlayerDetected())
        {
            stateTimer = enemy.battleTime;

            if ((enemy.transform.position.x - player.position.x) < enemy.attackDistance ) 
            {
                if (CanAttack())
                    stateMachine.ChangeState(enemy.skeletonAttackState);
            }
        }
        else
        {
            if ((stateTimer < 0 || Vector3.Distance(player.transform.position, enemy.transform.position) > 7)/* && !enemy.IsPlayerDetected()*/)
            {
                stateMachine.ChangeState(enemy.skeletonIdleState);
                //enemy.SetVelocity(enemy.moveSpeed * moveDir, rb.velocity.y);
            }
                
        }

        if (player.position.x > enemy.transform.position.x)
        {
            moveDir = 1;
        }
        else if (player.position.x < enemy.transform.position.x)
        {
            moveDir = -1;
        }
    }

    private bool CanAttack()
    {
        if(Time.time >= enemy.lastTimeAttacked + enemy.attackCooldown)
        {
            enemy.attackCooldown = Random.Range(enemy.minAttackCooldown, enemy.maxAttackCooldown);
            enemy.lastTimeAttacked= Time.time;
            return true;
        }

        return false;
    }
}
