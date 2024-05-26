using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReaperMoveState : ReaperFlyingState
{
    private float maxMoveTime = 10f;
    public ReaperMoveState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Reaper _reaper) : base(stateMachine, enemyBase, animBoolName, _reaper)
    {
        enemy = _reaper;
    }

    public override void Enter()
    {
        base.Enter();
        //enemy.currentDestination = null;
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
        if (Vector3.Distance(enemy.transform.position,
           enemy.currentDestination.position) < enemy.stoppingDistance)
        {
            enemy.stateMachine.ChangeState(enemy.idleState);
            // Move to the next waypoint
        }

        // Check for obstacles or other conditions to trigger state changes
        if (enemy.IsWallDetected())
        {
            enemy.stateMachine.ChangeState(enemy.idleState);
        }

       
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        enemy.Rigid.velocity = enemy.flyingDirection * enemy.moveSpeed;
        Quaternion targetRotation = Quaternion.LookRotation(enemy.flyingDirection);
        enemy.Rigid.MoveRotation(targetRotation);
    }
}
