using System.Collections;
using UnityEngine;

public class SlimeDamageState : EnemyState
{

    private Enemy_Slime enemy;

    public SlimeDamageState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Slime _enemy) : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();

        //enemy.anim.SetBool(enemy.lastAnimBoolName, true);
        //enemy.anim.speed = 0;
        //enemy.cd.enabled = false;
        triggerCalled = false;
        if (enemy.Stats.isDead)
        {
            stateMachine.ChangeState(enemy.deadState);
        }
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