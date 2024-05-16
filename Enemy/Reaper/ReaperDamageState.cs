using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReaperDamageState : EnemyState
{
    Enemy_Reaper enemy;
    public ReaperDamageState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Reaper _reaper) : base(stateMachine, enemyBase, animBoolName)
    {
        enemy = _reaper;
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Just received damage and were in the damaged state");
        triggerCalled = false;

        if (enemy.Stats.isDead)
        {
            enemy.Die();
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
            stateMachine.ChangeState(enemy.battleState);
        }
    }
}
