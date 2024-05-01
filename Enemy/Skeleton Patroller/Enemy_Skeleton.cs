using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Enemy_Skeleton : Enemy
{
    #region States
    public SkeletonIdleState skeletonIdleState { get; private set; }
    public SkeletonMoveState skeletonMoveState { get; private set; }
    public SkeletonBattleState skeletonBattleState { get; private set; }
    public SkeletonAttackState skeletonAttackState { get; private set; }
    public SkeletonStunnedState skeletonStunState { get; private set; }
    public SkeletonDeadState skeletonDeadState { get; private set; }
    public SkeletonPursuitState skeletonPursuitState { get; private set; }
    #endregion

    [Header("Navigation")]
    public NavMeshAgent navMeshAgent;
    public List<Transform> waypoints;
    public int currentWaypointIndex = 0;

    public TextMeshProUGUI debug;

    protected override void Awake()
    {
        base.Awake();
        skeletonIdleState = new SkeletonIdleState(stateMachine, this, "Idle", this);
        skeletonMoveState = new SkeletonMoveState(stateMachine, this, "Move", this);
        //Move is used for the battle state because this is where we approach the player
        skeletonBattleState = new SkeletonBattleState(stateMachine, this, "Battle", this);
        skeletonAttackState = new SkeletonAttackState(stateMachine, this, "Attack", this);
        skeletonStunState = new SkeletonStunnedState(stateMachine, this, "Stunned", this);
        skeletonDeadState = new SkeletonDeadState(stateMachine, this, "Die", this);
        skeletonPursuitState = new SkeletonPursuitState(stateMachine, this, "Move", this);

        
    }

    protected override void Start()
    {
        base.Start();
        navMeshAgent = GetComponent<NavMeshAgent>();
        stateMachine.Initialize(skeletonIdleState);
    }

    protected override void Update()
    {
        base.Update();
        stateMachine.currentState.Update();

        debug.text = stateMachine.currentState.ToString();
    }

    public override bool CanBeStunned()
    {
        if (base.CanBeStunned())
        {
            stateMachine.ChangeState(skeletonStunState);
            return true;
        }

        return false;
    }

    public override void Die()
    {
        base.Die();
        stateMachine.ChangeState(skeletonDeadState);

    }
}
