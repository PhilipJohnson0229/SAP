using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArcherGroundedState : EnemyState
{
    protected Transform player;
    protected Enemy_Archer enemy;

    public ArcherGroundedState(EnemyStateMachine _stateMachine, Enemy _enemyBase, string _animBoolName, Enemy_Archer _enemy) : base(_stateMachine, _enemyBase, _animBoolName)
    {
        this.enemy = _enemy;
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
        distanceToPlayer = Mathf.Abs(Vector3.Distance(enemy.transform.position, player.transform.position));
        bool closeEnoughToAttack = distanceToPlayer < enemy.attackRange;

        if (closeEnoughToAttack || distanceToPlayer < enemy.aggroRange)
        {
            stateMachine.ChangeState(enemy.battleState);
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
