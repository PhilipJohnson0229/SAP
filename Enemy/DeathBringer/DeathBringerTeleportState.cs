using System.Collections;
using UnityEngine;

public class DeathBringerTeleportState : EnemyState
{

    private Enemy_DeathBringer enemy;

    public DeathBringerTeleportState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_DeathBringer _enemy) : base(_stateMachine, _enemyBase, _animBoolName)
    {
        enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();

        enemy.Stats.MakeInvincible(true);
    }

    public override void Update()
    {
        base.Update();

       

        if (triggerCalled)
        {
            if (enemy.CanDoSpellCast())
            {
                stateMachine.ChangeState(enemy.spellCastState);
            }
            else
                stateMachine.ChangeState(enemy.battleState);
        }

        
    }

    public override void Exit()
    {
        base.Exit();

        enemy.Stats.MakeInvincible(false);
    }
}
