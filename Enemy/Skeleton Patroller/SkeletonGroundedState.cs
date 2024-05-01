using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class SkeletonGroundedState : EnemyState
{
    protected Enemy_Skeleton enemy;
    protected Player player;

    public SkeletonGroundedState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Skeleton _enemy) : base(stateMachine, enemyBase, animBoolName, _enemy)
    {
        enemy = _enemy;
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
                !(stateMachine.currentState == enemy.skeletonBattleState ||
                stateMachine.currentState == enemy.skeletonAttackState ||
                stateMachine.currentState == enemy.skeletonPursuitState))
            {
                if (distanceToPlayer < enemy.attackRange)
                {
                    stateMachine.ChangeState(enemy.skeletonBattleState);
                }

                if (distanceToPlayer <= enemy.detectionRange && enemy.CanSeePlayer())
                {
                    if (!enemy.isPursuing)
                    {
                        enemy.isPursuing = true;
                        //well make this a state
                        stateMachine.ChangeState(enemy.skeletonPursuitState);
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
