using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeMoveState : SlimeGroundedState
{
    public SlimeMoveState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Slime _enemy) : base(stateMachine, enemyBase, animBoolName, _enemy)
    {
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

        enemy.SetVelocity(enemy.moveSpeed * enemy.facingDir, rb.velocity.y);

        // Check if enemy has reached current waypoint
        if (enemy.navMeshAgent.remainingDistance < enemy.navMeshAgent.stoppingDistance)
        {
            enemy.stateMachine.ChangeState(enemy.idleState);
            // Move to the next waypoint
        }

        // Check for obstacles or other conditions to trigger state changes
        if (enemy.IsWallDetected() || !enemy.IsGroundDetected())
        {
            enemy.stateMachine.ChangeState(enemy.idleState);
        }

    }
}
