using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShadyDamageState : EnemyState
{
    private Enemy_Shady enemy;

    public ShadyDamageState(Enemy enemyBase, EnemyStateMachine stateMachine, string animBoolName, Enemy_Shady _enemy) : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Just received damage and were in the damaged state");
        triggerCalled = false;
        if (enemy.Stats.isDead)
        {
            stateMachine.ChangeState(enemy.deadState);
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
