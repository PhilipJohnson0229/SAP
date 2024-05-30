using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReaperIdleState : ReaperFlyingState
{
    public ReaperIdleState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Reaper _reaper) : base(stateMachine, enemyBase, animBoolName, _reaper)
    {
        enemy = _reaper;
    }

    public override void Enter()
    {
        base.Enter();
        stateTimer = enemy.idleTime;
        enemy.SetZeroVelocity();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        distanceToPlayer = Mathf.Abs(Vector3.Distance(enemy.transform.position, player.transform.position));
        bool readyToAttack = distanceToPlayer < enemy.attackRange;

        if (readyToAttack)
        {
            stateMachine.ChangeState(enemy.battleState);
        }

        if (stateTimer < 0)
        {
            stateMachine.ChangeState(enemy.moveState);
        }
    }
}
