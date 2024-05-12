using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArcherDamageState : EnemyState
{
    private Enemy_Archer enemy;

    public ArcherDamageState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Archer _enemy) : base(stateMachine, enemyBase, animBoolName)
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
