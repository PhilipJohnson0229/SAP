using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReaperAttackState : EnemyState
{
    Enemy_Reaper enemy;
    public ReaperAttackState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Reaper _reaper) : base(stateMachine, enemyBase, animBoolName)
    {
        enemy = _reaper;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
        enemy.lastTimeAttacked = Time.time;
    }

    public override void Update()
    {
        base.Update();
        //We dont really want the enemy to move while attacking
        enemy.SetZeroVelocity();

        if (triggerCalled)
        {
            stateMachine.ChangeState(enemy.battleState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
