using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Enemy_DeathBringer : Enemy
{
    #region States
    public DeathBringerBattleState battleState { get ; private set; }
    public DeathBringerAttackState attackState { get ; private set; }
    public DeathBringerIdleState idleState { get ; private set; }
    public DeathBringerDeadState deadState { get ; private set; }
    public DeathBringerSpellCastState spellCastState { get ; private set; }
    public DeathBringerTeleportState teleportState { get ; private set; }

    #endregion
    public bool bossFightBegun;

    [Header("Spell cast details")]
    [SerializeField] private GameObject spellPrefab;
    public int amountOfSpells;
    public float spellCooldown;
    public float lastTimeCast;
    [SerializeField] private float spellStateCooldown;
    [SerializeField] private Vector3 spellOffset;

    [Header("Teleport details")]
    //[SerializeField] private BoxCollider arena;
    [SerializeField] private Vector2 surroundingCheckSize;
    public float chanceToTeleport;
    public float defaultChanceToTeleport = 25;

    public Transform[] spawnpoints;
    public NavMeshAgent navMeshAgent;
    public TMP_Text debugText;

    protected override void Awake()
    {
        base.Awake();

        idleState = new DeathBringerIdleState(this, stateMachine, "Idle", this);

        battleState = new DeathBringerBattleState(this, stateMachine, "Move", this);
        attackState = new DeathBringerAttackState(this, stateMachine, "Attack", this);

        deadState = new DeathBringerDeadState(this, stateMachine, "Death", this);
        spellCastState = new DeathBringerSpellCastState(this, stateMachine, "SpellCast", this);
        teleportState = new DeathBringerTeleportState(this, stateMachine, "Teleport", this);
    }

    protected override void Start()
    {
        base.Start();
        navMeshAgent = GetComponent<NavMeshAgent>();
        stateMachine.Initialize(idleState);
    }

    protected override void Update()
    {
        base.Update();
        debugText.text = stateMachine.currentState.ToString();
    }
    public override void Die()
    {
        base.Die();
        stateMachine.ChangeState(deadState);

    }

    public void CastSpell()
    {
        Player player = PlayerManager.instance.player;


        float xOffset = 0;

        if (player.Rigid.velocity.x != 0)
            xOffset = player.facingDir * spellOffset.x;

        Vector3 spellPosition = new Vector3(player.transform.position.x + xOffset, player.transform.position.y + spellOffset.y, player.transform.position.z + spellOffset.z);

        GameObject newSpell = Instantiate(spellPrefab, spellPosition, Quaternion.identity);
        newSpell.GetComponent<DeathBringerSpell_Controller>().SetupSpell(Stats);
    }

    public void FindPosition()
    {
        Debug.Log("Looking for new position");
        /*float x = Random.Range(arena.bounds.min.x + 3, arena.bounds.max.x - 3);
        float y = Random.Range(arena.bounds.min.y + 3, arena.bounds.max.y - 3);*/
        int index = Random.Range(0,5);

        if(Vector3.Distance(PlayerManager.instance.player.transform.position, spawnpoints[index].position) < 2)
        {
            FindPosition();
        }

        transform.position = spawnpoints[index].position;
       
    }


    private RaycastHit2D GroundBelow() => Physics2D.Raycast(transform.position, Vector2.down, 100, whatIsGround);
    private bool SomethingIsAround() => Physics2D.BoxCast(transform.position, surroundingCheckSize, 0, Vector2.zero, 0, whatIsGround);




    public bool CanTeleport()
    {
        if (Random.Range(0, 100) <= chanceToTeleport)
        {
            chanceToTeleport = defaultChanceToTeleport;
            return true;
        }

        return false;
    }

    public bool CanDoSpellCast()
    {
        if (Time.time >= lastTimeCast + spellStateCooldown)
        {
            return true;
        }

        return false;
    }
}
