using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonDaamgeState : EnemyState
{
    private Enemy_Skeleton enemy;

    public SkeletonDaamgeState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Skeleton _enemy) : base(stateMachine, enemyBase, animBoolName, _enemy)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Just received damage and were in the damaged state");
        triggerCalled = false;
        if(enemy.Stats.isDead)
        {
            stateMachine.ChangeState(enemy.skeletonDeadState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (triggerCalled)
        {
            stateMachine.ChangeState(enemy.skeletonBattleState);
        }
    }
}
