using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReaperPursuitState : EnemyState
{
    Enemy_Reaper enemy;
    public ReaperPursuitState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Reaper _reaper) : base(stateMachine, enemyBase, animBoolName)
    {
        enemy = _reaper;
    }

    public override void Enter()
    {
        base.Enter();
        enemy.isPursuing = true;
        enemy.isStopped = false;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        distanceToPlayer = Mathf.Abs(Vector3.Distance(enemy.transform.position, PlayerManager.instance.player.transform.position));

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
            enemy.currentDestination = PlayerManager.instance.player.transform;
            enemy.flyingDirection = (PlayerManager.instance.player.transform.position - enemy.transform.position).normalized;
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
