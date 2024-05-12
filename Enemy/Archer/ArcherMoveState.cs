using System.Collections;
using UnityEngine;


public class ArcherMoveState : ArcherGroundedState
{
    public ArcherMoveState(EnemyStateMachine _stateMachine, Enemy _enemyBase, string _animBoolName, Enemy_Archer _enemy) : base(_stateMachine, _enemyBase, _animBoolName, _enemy)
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
