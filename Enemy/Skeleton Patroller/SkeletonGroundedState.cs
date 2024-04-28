using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonGroundedState : EnemyState
{
    protected Enemy_Skeleton enemy;
    protected Transform player;
    public SkeletonGroundedState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Skeleton _enemy) : base(stateMachine, enemyBase, animBoolName, _enemy)
    {
        enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(Vector3.Distance(enemy.transform.position, player.transform.position) < enemy.agroDistance)
        {
            stateMachine.ChangeState(enemy.skeletonBattleState);
        }
    }

    protected void SetDestinationToNextWaypoint()
    {
        enemy.navMeshAgent.isStopped = false;
        // Check if waypoints list is empty or null
        if (enemy.waypoints == null || enemy.waypoints.Count == 0)
        {
            Debug.LogWarning("No waypoints assigned to enemy!");
            return;
        }

        // Select a random index within the range of the waypoints list
        int randomIndex = Random.Range(0, enemy.waypoints.Count);
        enemy.currentWaypointIndex = randomIndex;

        while (randomIndex == enemy.currentWaypointIndex)
        {
            randomIndex = Random.Range(0, enemy.waypoints.Count);
        }
        
        enemy.navMeshAgent.SetDestination(enemy.waypoints[randomIndex].position);
    }
}
