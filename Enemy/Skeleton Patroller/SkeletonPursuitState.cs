using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SkeletonPursuitState : EnemyState
{
    Enemy_Skeleton enemy;
    public SkeletonPursuitState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Skeleton _enemy) : base(stateMachine, enemyBase, animBoolName, _enemy)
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
            stateMachine.ChangeState(enemy.skeletonBattleState);
        }

        if (distanceToPlayer > enemy.aggroRange)
        {
            stateMachine.ChangeState(enemy.skeletonIdleState);
        }

        if (enemy.isPursuing)
        {
            enemy.navMeshAgent.SetDestination(PlayerManager.instance.player.transform.position);
            Debug.Log("Walking towards the player");
        }
    }

    
}
