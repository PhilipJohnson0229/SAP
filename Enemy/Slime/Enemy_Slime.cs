using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public enum SlimeType { big,medium,small}

public class Enemy_Slime : Enemy
{
    #region States

    public SlimeIdleState idleState { get; private set; }
    public SlimeMoveState moveState { get; private set; }
    public SlimePursuitState pursuitState { get; private set; }
    public SlimeBattleState battleState { get; private set; }
    public SlimeAttackState attackState { get; private set; }
    public SlimeStunnedState stunnedState { get; private set; }
    public SlimeDeadState deadState { get; private set; }
    public SlimeDamageState damageState { get; private set; }
    #endregion

    [Header("Slime spesific")]
    [SerializeField] private SlimeType slimeType;
    [SerializeField] private int slimesToCreate;
    [SerializeField] private GameObject slimePrefab;
    [SerializeField] private Vector3 minCreationVelocity;
    [SerializeField] private Vector3 maxCreationVelocity;

    [Header("Navigation")]
    public NavMeshAgent navMeshAgent;
    public List<Transform> waypoints;
    public int currentWaypointIndex = 0;

    public TextMeshProUGUI debug;
    EnemyStats enemyStats;

    protected override void Awake()
    {
        base.Awake();

        idleState = new SlimeIdleState(stateMachine, this, "Idle", this);
        moveState = new SlimeMoveState(stateMachine, this, "Move", this);
        battleState = new SlimeBattleState(stateMachine, this, "Move", this);
        attackState = new SlimeAttackState(stateMachine, this, "Attack", this);
        stunnedState = new SlimeStunnedState(stateMachine, this, "Stunned", this);
        deadState = new SlimeDeadState(stateMachine, this, "Idle", this);
        pursuitState = new SlimePursuitState(stateMachine, this, "Move", this);
        damageState = new SlimeDamageState(stateMachine, this, "Damage", this);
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

        if (slimeType == SlimeType.small)
            return;

        CreateSlimes(slimesToCreate, slimePrefab);

    }

    private void CreateSlimes(int _amountOfSlimes, GameObject _slimePrefab)
    {
        for (int i = 0; i < _amountOfSlimes; i++)
        {
            GameObject newSlime = Instantiate(_slimePrefab, transform.position, Quaternion.identity);

            newSlime.GetComponent<Enemy_Slime>().SetupSlime(waypoints);
        }
    }

    public void SetupSlime(List<Transform> _waypoints)
    {

        float xVelocity = Random.Range(minCreationVelocity.x, maxCreationVelocity.x);
        float zVelocity = Random.Range(minCreationVelocity.z, maxCreationVelocity.z);
        float yVelocity = Random.Range(minCreationVelocity.y, maxCreationVelocity.y);

        isKnocked = true;

        waypoints = _waypoints;

        GetComponent<Rigidbody>().velocity = new Vector3(xVelocity, yVelocity, zVelocity);

        Invoke("CancelKnockback", 1.5f);
    }

    private void CancelKnockback(){
        isKnocked = false;
    }
}
