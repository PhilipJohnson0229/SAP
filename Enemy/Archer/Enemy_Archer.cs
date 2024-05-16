using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class Enemy_Archer : Enemy
{
    #region States
    public ArcherIdleState idleState { get; private set; }
    public ArcherMoveState moveState { get; private set; }
    public ArcherBattleState battleState { get; private set; }
    public ArcherAttackState attackState { get; private set; }
    public ArcherDeadState deadState { get; private set; }
    public ArcherStunnedState stunnedState { get; private set; }
    public ArcherJumpState jumpState { get; private set; }
    public ArcherDamageState damageState { get; private set; }
    #endregion

    [Header("Archer spisifc info")]
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private float arrowSpeed;
    [SerializeField] private float arrowDamage;

    public Vector2 jumpVelocity;
    public float jumpCooldown;
    public float safeDistance; // how close palyer should be to trigger jump on battle state
    [HideInInspector] public float lastTimeJumped;

    [Header("Additional collision check")]
    [SerializeField] private Transform groundBehindCheck;
    [SerializeField] private Vector2 groundBehindCheckSize;

    [Header("Navigation")]
    public NavMeshAgent navMeshAgent;
    public List<Transform> waypoints;
    public int currentWaypointIndex = 0;

    public TextMeshProUGUI debug;
    EnemyStats enemyStats;

    protected override void Awake()
    {
        base.Awake();

        idleState = new ArcherIdleState(stateMachine, this, "Idle", this);
        moveState = new ArcherMoveState(stateMachine, this, "Move", this);
        battleState = new ArcherBattleState(stateMachine, this, "Idle", this);
        attackState = new ArcherAttackState(stateMachine, this, "Attack", this);
        deadState = new ArcherDeadState(stateMachine, this, "Move", this);
        stunnedState = new ArcherStunnedState(stateMachine, this, "Stunned", this);
        jumpState = new ArcherJumpState(stateMachine, this, "Jump", this);
        damageState = new ArcherDamageState(stateMachine, this, "Damage", this);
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
        GameObject newArrow = Instantiate(arrowPrefab, attackCheck.position, attackCheck.rotation);

        // Set up the arrow with initial velocity in the forward direction
        newArrow.GetComponent<Arrow_Controller>().SetupArrow(arrowSpeed, Stats);
    }

    public bool GroundBehind() => Physics2D.BoxCast(groundBehindCheck.position, groundBehindCheckSize, 0, Vector2.zero,0, whatIsGround);
    public bool WallBehind() => Physics2D.Raycast(wallCheck.position, Vector2.right * -facingDir, wallCheckDistance + 2, whatIsGround);

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        Gizmos.DrawWireCube(groundBehindCheck.position,groundBehindCheckSize);
    }
}
