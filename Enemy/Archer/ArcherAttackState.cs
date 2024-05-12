using System.Collections;
using UnityEngine;

public class ArcherAttackState : EnemyState
{
    private Enemy_Archer enemy;

    public ArcherAttackState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Archer _enemy) : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemy = _enemy;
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

        enemy.SetZeroVelocity();



        if (triggerCalled)
            stateMachine.ChangeState(enemy.battleState);
    }
}
