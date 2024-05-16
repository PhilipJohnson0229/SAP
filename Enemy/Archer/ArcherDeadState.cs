using System.Collections;
using UnityEngine;


public class ArcherDeadState : EnemyState
{
    private Enemy_Archer enemy;

    public ArcherDeadState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Archer _enemy) : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();

        enemy.Anim.SetBool(enemy.lastAnimBoolName, true);
        enemy.Anim.speed = 0;
        enemy.cd.enabled = false;

        stateTimer = .15f;

        if (enemy.targetLock != null)
        {
            enemy.targetLock.removeLockOnCapability();
        }
    }

    public override void Exit()
    {
        base.Exit();
        if (enemy.targetLock != null)
        {
            enemy.targetLock.addLockOnCapability();
        }
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer > 0)
            rb.velocity = new Vector2(0, 10);
    }
}
