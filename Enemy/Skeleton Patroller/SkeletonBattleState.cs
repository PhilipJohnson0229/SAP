using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonBattleState : SkeletonGroundedState
{
    private int moveDir;
    public SkeletonBattleState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Skeleton _enemy) : base(stateMachine, enemyBase, animBoolName, _enemy)
    {
        enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
        enemy.SetZeroVelocity();
        stateTimer = enemy.battleTime;
        player = PlayerManager.instance.player;


        if (player.GetComponent<PlayerStats>().isDead)
            stateMachine.ChangeState(enemy.skeletonMoveState);

        enemy.navMeshAgent.isStopped = true;

        RotateToFacePlayer();

        enemy.isPursuing = false;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (player.Stats.isDead)
        {
            stateMachine.ChangeState(enemy.skeletonIdleState);
        }

        distanceToPlayer = Mathf.Abs(Vector3.Distance(enemy.transform.position, player.transform.position));
        bool readyToAttack = distanceToPlayer < enemy.attackRange;

        if (readyToAttack)
        {
            stateTimer = enemy.battleTime;

            if (CanAttack())
                stateMachine.ChangeState(enemy.skeletonAttackState);
        }
        else if (enemy.CanSeePlayer() && !readyToAttack && distanceToPlayer < enemy.aggroRange)
        {
            stateMachine.ChangeState(enemy.skeletonPursuitState);
        }
        else if(stateTimer < 0)
        {
            stateMachine.ChangeState(enemy.skeletonIdleState);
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

    private void RotateToFacePlayer()
    {
        Vector3 rotation = Quaternion.LookRotation(player.transform.position - enemy.transform.position).eulerAngles;
        rotation.x = 0f;

        enemy.transform.rotation = Quaternion.Euler(rotation);
    }


}
