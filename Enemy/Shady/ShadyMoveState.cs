using System.Collections;
using UnityEngine;


public class ShadyMoveState : ShadyGroundedState
{
    public ShadyMoveState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Shady _enemy) : base(_enemyBase, _stateMachine, _animBoolName, _enemy)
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


