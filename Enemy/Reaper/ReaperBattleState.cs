using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReaperBattleState : EnemyState
{
    private Enemy_Reaper enemy;
    private Player player;
    public ReaperBattleState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Reaper _reaper) : base(stateMachine, enemyBase, animBoolName)
    {
        enemy = _reaper;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player;

        if (player.GetComponent<PlayerStats>().isDead)
            stateMachine.ChangeState(enemy.moveState);
        enemy.SetZeroVelocity();
        stateTimer = enemy.battleTime;


        enemy.isStopped = true;

        RotateToFacePlayer();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (player.Stats.isDead)
        {
            stateMachine.ChangeState(enemy.idleState);
        }

        distanceToPlayer = Mathf.Abs(Vector3.Distance(enemy.transform.position, player.transform.position));
        bool readyToAttack = distanceToPlayer < enemy.attackRange;

        if (readyToAttack)
        {
            stateTimer = enemy.battleTime;

            if (CanAttack())
                stateMachine.ChangeState(enemy.attackState);
        }
        else if (enemy.CanSeePlayer() && !readyToAttack && distanceToPlayer < enemy.aggroRange)
        {
            stateMachine.ChangeState(enemy.pursuitState);
        }
        else if (stateTimer < 0 && distanceToPlayer > enemy.aggroRange)
        {
            stateMachine.ChangeState(enemy.idleState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    private bool CanAttack()
    {
        if (Time.time >= enemy.lastTimeAttacked + enemy.attackCooldown)
        {
            enemy.attackCooldown = Random.Range(enemy.minAttackCooldown, enemy.maxAttackCooldown);
            enemy.lastTimeAttacked = Time.time;
            return true;
        }

        return false;
    }

    private void RotateToFacePlayer()
    {
        Vector3 rotation = Quaternion.LookRotation(player.transform.position - enemy.transform.position).eulerAngles;
        rotation.x = 0f;

        enemy.transform.rotation = Quaternion.Euler(rotation);
    }
}
