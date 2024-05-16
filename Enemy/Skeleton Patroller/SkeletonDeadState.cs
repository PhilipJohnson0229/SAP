using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonDeadState : EnemyState
{
    private Enemy_Skeleton enemy;

    public SkeletonDeadState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Skeleton _enemy) : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();

        //enemy.anim.SetBool(enemy.lastAnimBoolName, true);
        //enemy.anim.speed = 0;
        enemy.cd.enabled = false;

        stateTimer = .15f;

        //release locked camera if locked on
        if (PlayerManager.instance.player.Cam.isZLocked())
        {
            PlayerManager.instance.player.Cam.enemy = null;
        }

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
