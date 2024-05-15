using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReaperFlyingState : EnemyState
{
    protected Enemy_Reaper enemy;
    protected Player player;
    //protected Vector3 direction;

    public ReaperFlyingState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Reaper _reaper) : base(stateMachine, enemyBase, animBoolName)
    {
        enemy = _reaper;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        distanceToPlayer = Vector3.Distance(enemy.transform.position, player.transform.position);

        if (!player.Stats.isDead)
        {
            if (
                !(stateMachine.currentState == enemy.battleState ||
                stateMachine.currentState == enemy.attackState ||
                stateMachine.currentState == enemy.pursuitState))
            {
                if (distanceToPlayer < enemy.attackRange)
                {
                    stateMachine.ChangeState(enemy.battleState);
                }

                if (distanceToPlayer <= enemy.detectionRange && enemy.CanSeePlayer())
                {
                    if (!enemy.isPursuing)
                    {
                        enemy.isPursuing = true;
                        //well make this a state
                        stateMachine.ChangeState(enemy.pursuitState);
                    }
                }
                else if (enemy.isPursuing && distanceToPlayer > enemy.aggroRange)
                {
                    enemy.StopPursuit();
                }
            }
        }
    }


    protected void SetDestinationToNextWaypoint()
    {
        enemy.isStopped = false;
        // Check if waypoints list is empty or null
        if (enemy.waypoints == null || enemy.waypoints.Count == 0)
        {
            Debug.LogWarning("No waypoints assigned to enemy!");
            return;
        }

        // Select a random index within the range of the waypoints list
        int randomIndex = Random.Range(0, enemy.waypoints.Count);
        enemy.currentWaypointIndex = randomIndex;

        /*while (randomIndex == enemy.currentWaypointIndex)
        {
            randomIndex = Random.Range(0, enemy.waypoints.Count);
            enemy.currentWaypointIndex = randomIndex;
        }*/

        //enemy.navMeshAgent.SetDestination(enemy.waypoints[randomIndex].position);
        //we have our destination, now we need to move to it
        //we also need to rotate towards it.
        // Set the velocity to move towards the waypoint
        // Get the direction to the next waypoint
        enemy.currentDestination = enemy.waypoints[randomIndex];
        enemy.flyingDirection = (enemy.waypoints[randomIndex].position - enemy.transform.position).normalized;
    }
}
