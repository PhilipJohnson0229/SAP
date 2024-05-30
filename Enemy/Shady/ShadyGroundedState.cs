using UnityEngine;


public class ShadyGroundedState : EnemyState
{

    protected Transform player;
    protected Enemy_Shady enemy;
    public ShadyGroundedState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Shady _enemy) : base(_stateMachine,_enemyBase, _animBoolName)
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
        enemy.Anim.SetFloat("speed", enemy.Rigid.velocity.z);
        distanceToPlayer = Mathf.Abs(Vector3.Distance(enemy.transform.position, player.transform.position));
        bool readyToAttack = distanceToPlayer < enemy.attackRange;

        if (readyToAttack || distanceToPlayer < enemy.aggroRange)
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