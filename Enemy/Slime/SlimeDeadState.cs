using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeDeadState : EnemyState
{
    private Enemy_Slime enemy;

    public SlimeDeadState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Slime _enemy) : base(stateMachine, enemyBase, animBoolName)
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

        //release locked camera if locked on
        if (PlayerManager.instance.player.Cam.isZLocked())
        {
            PlayerManager.instance.player.Cam.enemy = null;
        }
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer > 0)
            rb.velocity = new Vector3(0, 5, 0);
    }
}
