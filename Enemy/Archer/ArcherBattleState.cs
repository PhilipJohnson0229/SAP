using System.Collections;
using UnityEngine;


public class ArcherBattleState : EnemyState
{
    private Transform player;
    private Enemy_Archer enemy;
    private int moveDir;

    public ArcherBattleState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Archer _enemy) : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();

        player = PlayerManager.instance.player.transform;

        if (player.GetComponent<PlayerStats>().isDead)
            stateMachine.ChangeState(enemy.moveState);
        enemy.SetZeroVelocity();
        stateTimer = enemy.battleTime;
        

        enemy.navMeshAgent.isStopped = true;

        RotateToFacePlayer();

    }

    public override void Update()
    {
        base.Update();

        if (enemy.CanSeePlayer())
        {
            stateTimer = enemy.battleTime;

            if (Mathf.Abs(Vector3.Distance(enemy.transform.position, player.transform.position))
                < enemy.safeDistance)
            {
                if (CanJump())
                    stateMachine.ChangeState(enemy.jumpState);
            }

            if (Mathf.Abs(Vector3.Distance(enemy.transform.position, player.transform.position)) 
                < enemy.attackDistance)
            {
                if (CanAttack())
                    stateMachine.ChangeState(enemy.attackState);
            }
        }
        else
        {
            if (stateTimer < 0 || Vector3.Distance(player.transform.position, enemy.transform.position) > 20)
                stateMachine.ChangeState(enemy.idleState);
        }

        enemy.attackCheck.LookAt(player);
    }

 

    public override void Exit()
    {
        base.Exit();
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

    private bool CanJump()
    {
        if (enemy.GroundBehind() == false || enemy.WallBehind() == true)
            return false;


        if (Time.time >= enemy.lastTimeJumped + enemy.jumpCooldown)
        {

            enemy.lastTimeJumped = Time.time;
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


