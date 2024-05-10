using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeGroundedState : EnemyState
{
    protected Enemy_Slime enemy;
    protected Player player;

    public SlimeGroundedState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Slime _enemy) : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemy = _enemy;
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
                stateMachine.currentState == enemy.attackState))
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
