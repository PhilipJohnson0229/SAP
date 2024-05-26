using UnityEngine;


public class DeathBringerDeadState : EnemyState
{
    private Enemy_DeathBringer enemy;

    public DeathBringerDeadState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_DeathBringer enemy) : base(_stateMachine, _enemyBase, _animBoolName)
    {
        this.enemy = enemy;
    }

    public override void Enter()
    {
        base.Enter();

        //enemy.anim.SetBool(enemy.lastAnimBoolName, true);
        //enemy.anim.speed = 0;
        enemy.Stats.MakeInvincible(true);
        enemy.SetZeroVelocity();
        stateTimer = .15f;
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer > 0) { }
            //rb.velocity = new Vector2(0, 10);
    }
}
