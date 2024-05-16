using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Enemy_Reaper : Enemy
{
    #region States
    public ReaperIdleState idleState {  get; private set; }
    public ReaperMoveState moveState { get; private set; }
    public ReaperPursuitState pursuitState { get; private set; }
    public ReaperBattleState battleState { get; private set; }
    public ReaperAttackState attackState { get; private set; }
    public ReaperDeathState deathState { get; private set; }
    public ReaperDamageState damageState { get; private set; }
    #endregion

    [Header("Navigation")]
    public List<Transform> waypoints;
    public Transform currentDestination;
    public Vector3 flyingDirection;
    public float stoppingDistance = 1f;
    public float remainingDistance;
    public int currentWaypointIndex = 0;
    public bool isStopped;

    public TextMeshProUGUI debug;
    EnemyStats enemyStats;

    protected override void Awake()
    {
        base.Awake();

        idleState = new ReaperIdleState(stateMachine, this, "Idle", this);
        moveState = new ReaperMoveState(stateMachine, this, "Move", this);
        pursuitState = new ReaperPursuitState(stateMachine, this, "Move", this);
        battleState = new ReaperBattleState(stateMachine, this, "Move", this);
        attackState = new ReaperAttackState(stateMachine, this, "Attack", this);
        deathState = new ReaperDeathState(stateMachine, this, "Death", this);
        damageState = new ReaperDamageState(stateMachine, this, "Damage", this);
    }

    protected override void Start()
    {
        base.Start();

        enemyStats = GetComponent<EnemyStats>();
        stateMachine.Initialize(idleState);
        enemyStats.sm = stateMachine;
        enemyStats.damageState = damageState;
        targetLock = GetComponentInChildren<ObjectLockOn>();
    }

    protected override void Update()
    {
        base.Update();

        debug.text = stateMachine.currentState.ToString();
    }

    public override bool CanBeStunned()
    {
        if (base.CanBeStunned())
        {
            //stateMachine.ChangeState(skeletonStunState);
            return true;
        }

        return false;
    }

    public override void Die()
    {
        base.Die();
        stateMachine.ChangeState(deathState);

    }
}
