using UnityEngine;


public class ShadyDeadState : EnemyState
{

    private Enemy_Shady enemy;
    public ShadyDeadState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Shady _enemy) : base(_stateMachine, _enemyBase, _animBoolName)
    {
        this.enemy = _enemy;
    }


    public override void Enter()
    {
        base.Enter();

        enemy.SetZeroVelocity();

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

        if (triggerCalled)
            enemy.SelfDestroy();
    }
}
