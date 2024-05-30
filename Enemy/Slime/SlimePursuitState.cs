using System.Collections;
using UnityEngine;

public class SlimePursuitState : EnemyState
{

    Enemy_Slime enemy;
    public SlimePursuitState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Slime _enemy) : base(stateMachine, enemyBase, animBoolName)
    {
        enemy = _enemy;
    }

    // Start is called before the first frame update
    public override void Enter()
    {
        base.Enter();

        enemy.isPursuing = true;
        enemy.navMeshAgent.isStopped = false;
    }

    public override void Exit()
    {
        base.Exit();
    }

    // Update is called once per frame
    public override void Update()
    {
        base.Update();

        distanceToPlayer = Vector3.Distance(enemy.transform.position, PlayerManager.instance.player.transform.position);

        if (distanceToPlayer < enemy.attackDistance)
        {
            stateMachine.ChangeState(enemy.battleState);
        }

        if (distanceToPlayer > enemy.aggroRange || enemy.isWallDetected)
        {
            stateMachine.ChangeState(enemy.idleState);
        }

        if (enemy.isPursuing)
        {
            enemy.navMeshAgent.SetDestination(PlayerManager.instance.player.transform.position);
        }
    }

}
