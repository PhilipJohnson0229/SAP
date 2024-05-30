using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonIdleState : SkeletonGroundedState
{
    public SkeletonIdleState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Skeleton _enemy) : base(stateMachine, enemyBase, animBoolName, _enemy)
    {
        enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
        stateTimer = enemy.idleTime;
        enemy.SetZeroVelocity();
    }

    public override void Exit()
    {
        base.Exit();
        //AudioManager.instance.PlaySFX(14, enemy.transform);
    }

    public override void Update()
    {
        base.Update();

        distanceToPlayer = Mathf.Abs(Vector3.Distance(enemy.transform.position, player.transform.position));
        bool closeEnoughToAttack = distanceToPlayer < enemy.attackRange;

        if (closeEnoughToAttack)
        {
            stateMachine.ChangeState(enemy.skeletonBattleState);
        }

        if(stateTimer < 0)
        {
            stateMachine.ChangeState(enemy.skeletonMoveState);
        }


    }
}
