using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReaperDeathState : EnemyState
{
    Enemy_Reaper enemy;
    public ReaperDeathState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Reaper _reaper) : base(stateMachine, enemyBase, animBoolName)
    {
        enemy = _reaper;
    }

    public override void Enter()
    {
        base.Enter();
        enemy.gravity.useGravity = true;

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
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
