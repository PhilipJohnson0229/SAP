using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SkeletonMoveState : SkeletonGroundedState
{
    public SkeletonMoveState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Skeleton _enemy) : base(stateMachine, enemyBase, animBoolName, _enemy)
    {
        enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
        SetDestinationToNextWaypoint();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        // Check if enemy has reached current waypoint
        if (enemy.navMeshAgent.remainingDistance < enemy.navMeshAgent.stoppingDistance)
        {
            enemy.stateMachine.ChangeState(enemy.skeletonIdleState);
            // Move to the next waypoint
        }

        // Check for obstacles or other conditions to trigger state changes
        if (enemy.IsWallDetected() || !enemy.IsGroundDetected())
        {
            enemy.stateMachine.ChangeState(enemy.skeletonIdleState);
        }
    }
}
