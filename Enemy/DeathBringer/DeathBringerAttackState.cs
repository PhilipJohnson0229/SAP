using System.Collections;
using UnityEngine;

public class DeathBringerAttackState : EnemyState
{
    private Enemy_DeathBringer enemy;
    Player player;
    public DeathBringerAttackState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_DeathBringer _enemy) : base(_stateMachine, _enemyBase, _animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player;
        enemy.chanceToTeleport += 5;
        RotateToFacePlayer();
    }

    public override void Exit()
    {
        base.Exit();

        enemy.lastTimeAttacked = Time.time;

        enemy.SetZeroVelocity();
    }

    public override void Update()
    {
        base.Update();

        enemy.SetZeroVelocity();



        if (triggerCalled)
        {
            if (enemy.CanTeleport())
                stateMachine.ChangeState(enemy.teleportState);
            else
                stateMachine.ChangeState(enemy.battleState);
                
        }
    }
    private void RotateToFacePlayer()
    {
        Vector3 rotation = Quaternion.LookRotation(player.transform.position - enemy.transform.position).eulerAngles;
        rotation.x = 0f;

        enemy.transform.rotation = Quaternion.Euler(rotation);
    }

}
