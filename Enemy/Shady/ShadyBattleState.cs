using UnityEngine;


public class ShadyBattleState : EnemyState
{

    private Transform player;
    private Enemy_Shady enemy;
    private int moveDir;

    private float defaultSpeed;

    public ShadyBattleState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Shady _enemy) : base(_stateMachine,_enemyBase, _animBoolName)
    {
  
        this.enemy = _enemy;
    }


    public override void Enter()
    {
        base.Enter();

        defaultSpeed = enemy.moveSpeed;

        enemy.moveSpeed = enemy.battleStateMoveSpeed;

        player = PlayerManager.instance.player.transform;

        if (player.GetComponent<PlayerStats>().isDead)
            stateMachine.ChangeState(enemy.moveState);

        enemy.navMeshAgent.isStopped = true;

        RotateToFacePlayer();

        enemy.isPursuing = false;
    }

    public override void Update()
    {
        base.Update();

        /*if (enemy.CanSeePlayer())
        {
            stateTimer = enemy.battleTime;

            if (enemy.IsPlayerWIthinAttackRange() &&
                Vector3.Distance(
                    enemy.transform.position, player.transform.position
                    ) < enemy.attackDistance)
                enemy.Stats.KillEntity(); // this enteres dead state which triggers explosion + drop items and souls
                
        }
        else
        {
            if (stateTimer < 0 || Vector2.Distance(player.transform.position, enemy.transform.position) > 7)
                stateMachine.ChangeState(enemy.idleState);
        }*/

        if (PlayerManager.instance.player.Stats.isDead)
        {
            stateMachine.ChangeState(enemy.idleState);
        }

        distanceToPlayer = Mathf.Abs(Vector3.Distance(enemy.transform.position, player.transform.position));
        bool readyToAttack = distanceToPlayer < enemy.attackRange;

        if (readyToAttack)
        {
            stateTimer = enemy.battleTime;

            if (CanAttack())
                enemy.Stats.KillEntity();
        }
        else if (enemy.CanSeePlayer() && !readyToAttack && distanceToPlayer < enemy.aggroRange)
        {
            stateMachine.ChangeState(enemy.pursuitState);
        }
        else if (stateTimer < 0)
        {
            stateMachine.ChangeState(enemy.idleState);
        }

        enemy.SetVelocity(enemy.moveSpeed * moveDir, rb.velocity.y);
    }

    public override void Exit()
    {
        base.Exit();

        enemy.moveSpeed = defaultSpeed;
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
