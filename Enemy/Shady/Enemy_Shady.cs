using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class Enemy_Shady : Enemy
{
    #region States

    public ShadyIdleState idleState { get; private set; }
    public ShadyMoveState moveState { get; private set; }
    public ShadyDeadState deadState { get; private set; }
    public ShadyStunnedState stunnedState { get; private set; }
    public ShadyBattleState battleState { get; private set; }
    public ShadyDamageState damageState { get; private set;}
    public ShadyPursuitState pursuitState { get; private set;}
    #endregion

    [Header("Shady spesifics")]
    public float battleStateMoveSpeed;

    [SerializeField] private GameObject explosivePrefab;
    [SerializeField] private float growSpeed;
    [SerializeField] private float maxSize;

    [Header("Navigation")]
    public NavMeshAgent navMeshAgent;
    public List<Transform> waypoints;
    public int currentWaypointIndex = 0;

    public TextMeshProUGUI debug;
    EnemyStats enemyStats;

    protected override void Awake()
    {
        base.Awake();

        idleState = new ShadyIdleState(this, stateMachine, "Idle", this);
        moveState = new ShadyMoveState(this, stateMachine, "Move", this);
        deadState = new ShadyDeadState(this, stateMachine, "Death", this);
        stunnedState = new ShadyStunnedState(this, stateMachine, "Stunned",this);
        battleState = new ShadyBattleState(this, stateMachine, "MoveFast", this);
        damageState = new ShadyDamageState(this, stateMachine, "Damage", this);
        pursuitState = new ShadyPursuitState(this, stateMachine, "MoveFast", this);
    }

    protected override void Start()
    {
        base.Start();

        stateMachine.Initialize(idleState);
        navMeshAgent = GetComponent<NavMeshAgent>();
        enemyStats = GetComponent<EnemyStats>();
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
            stateMachine.ChangeState(stunnedState);
            return true;
        }

        return false;
    }

    public override void Die()
    {
        base.Die();
        stateMachine.ChangeState(deadState);

    }

    public override void AnimationSpecialAttackTrigger()
    {
        GameObject newExplosive = Instantiate(explosivePrefab, attackCheck.position, Quaternion.identity);
        newExplosive.GetComponent<Explosive_Controller>().SetupExplosive(Stats, growSpeed, maxSize, attackCheckRadius);

        cd.enabled = false;
        gravity.gravityScale = 0;
        SetZeroVelocity();
    }

    public void SelfDestroy() => Destroy(gameObject);

}
