using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(EnemyStats))]
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(EntityFX))]
public class Enemy : Entity
{
    public EnemyStateMachine stateMachine { get; private set; }

    public ObjectLockOn targetLock;

    [Header("Stunned info")]
    public float stunDuration = 1;
    public Vector3 stunDirection = new Vector3(10, 12, 0);
    protected bool canBeStunned;
    [SerializeField] protected GameObject counterImage;

    [Header("Move info")]
    public float moveSpeed = 1.5f;
    public float idleTime = 2;
    public float battleTime = 7;
    private float defaultMoveSpeed;

    [Header("Player Detection")]
    public float playerCheckDistance;
    public LayerMask whatIsPlayer;
    public Transform playerChecker;
    protected Ray playerDetectionRay;
    public RaycastHit isPlayerDetected;
    public float detectionRange = 10f;
    public float huntingRange;
    public float aggroRange = 15f;
    public bool isPursuing = false;

    [Header("AttackInfo")]
    public float attackRange = 2;
    public float attackDistance;
    public float attackCooldown;
    public float minAttackCooldown = 1;
    public float maxAttackCooldown = 2;
    public float lastTimeAttacked;

    public string lastAnimBoolName { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        stateMachine = new EnemyStateMachine();
        defaultMoveSpeed = moveSpeed;
    }

    protected override void Update()
    {
        base.Update();
        stateMachine.currentState.Update();
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        stateMachine.currentState.FixedUpdate();
        gravity.Tick();
    }

    public virtual void AssignLastAnimName(string _animBoolName) => lastAnimBoolName = _animBoolName;

    #region Time Control
    public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
        moveSpeed = moveSpeed * (1 - _slowPercentage);
        Anim.speed = Anim.speed * (1 - _slowPercentage);

        Invoke("ReturnDefaultSpeed", _slowDuration);
    }

    protected override void ReturnDefaultSpeed()
    {
        base.ReturnDefaultSpeed();

        moveSpeed = defaultMoveSpeed;
    }

    public virtual void FreezeTime(bool _timeFrozen)
    {
        if (_timeFrozen)
        {
            moveSpeed = 0;
            Anim.speed = 0;
            Debug.Log("Time frozen");
        }
        else
        {
            moveSpeed = defaultMoveSpeed;
            Anim.speed = 1;
            Debug.Log("Time frozen");
        }

       
    }

    public virtual void FreezeTimeFor(float _duration) => StartCoroutine(FreezeTimerCoroutine(_duration));

    protected virtual IEnumerator FreezeTimerCoroutine(float _seconds)
    {
        FreezeTime(true);

        yield return new WaitForSeconds(_seconds);

        FreezeTime(false);
    }
    #endregion

    #region Counter Attack Window
    public virtual void OpenCounterAttackWindow()
    {
        canBeStunned = true;
        //counterImage.SetActive(true);
    }

    public virtual void CloseCounterAttackWindow()
    {
        canBeStunned = false;
        //counterImage.SetActive(false);
    }
    #endregion

    public virtual bool CanBeStunned()
    {
        if (canBeStunned)
        {
            CloseCounterAttackWindow();
            return true;
        }

        return false;
    }

    /* public virtual bool IsPlayerWIthinAttackRange()
     {
         // Define the number of rows and columns in the grid
         int rowCount = 4; // Number of rows
         int columnCount = 4; // Number of columns

         // Define the maximum distance for the raycasts
         float maxDistance = playerCheckDistance;

         // Calculate the step size for the raycasts in each direction
         float stepSizeX = maxDistance / (columnCount - 1);
         float stepSizeY = maxDistance / (rowCount - 1);

         // Iterate over the rows and columns of the grid
         for (int row = 0; row < rowCount; row++)
         {
             for (int column = 0; column < columnCount; column++)
             {
                 // Calculate the starting position for the raycast
                 Vector3 startPosition = playerChecker.position +
                                          playerChecker.right * (column * stepSizeX - maxDistance / 2.0f) +
                                          playerChecker.up * (row * stepSizeY - maxDistance / 2.0f);

                 // Perform the raycast
                 if (Physics.Raycast(startPosition, playerChecker.forward, maxDistance, whatIsPlayer))
                 {
                     Debug.Log("Found the player for attack");
                     return true; // Player detected
                 }
             }
         }


         return false; // Player not detected
     }*/

    public bool CanSeePlayer()
    {
        Debug.Log("Looking for the player");
        RaycastHit hit;

        // Calculate the direction to the player
        Vector3 directionToPlayer = PlayerManager.instance.player.transform.position - transform.position;

        // Check if there's line of sight to the player using a SphereCast
        if (Physics.SphereCast(transform.position, huntingRange, directionToPlayer.normalized, out hit, whatIsPlayer))
        {
            Debug.Log("Found the player");
            return true;
        }

        return false;
    }

    public void StopPursuit()
    {
        isPursuing = false;
        if(Nav)
            Nav.ResetPath(); // Clear the path to stop pursuing
    }

    public virtual void AnimationTrigger() => stateMachine.currentState.AnimationFinishTrigger();
    public virtual void AnimationSpecialAttackTrigger() { }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Vector3 Pos2 = attackCheck.position + (attackCheck.forward * wallCheckDistance);
        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(attackCheck.position, Pos2 + (attackCheck.forward * attackDistance));

        // Define the maximum distance for the raycasts
        float maxDistance = playerCheckDistance;

       /* // Define the number of rows and columns in the grid
        int rowCount = 5; // Number of rows
        int columnCount = 5; // Number of columns

        // Calculate the step size for the raycasts in each direction
        float stepSizeX = maxDistance / (columnCount - 1);
        float stepSizeY = maxDistance / (rowCount - 1);

        // Draw raycasts in both rows and columns
        for (int row = 0; row < rowCount; row++)
        {
            for (int column = 0; column < columnCount; column++)
            {
                // Calculate the starting position for the raycast
                Vector3 startPosition = playerChecker.position +
                                         playerChecker.right * (column * stepSizeX - maxDistance / 2.0f) +
                                         playerChecker.up * (row * stepSizeY - maxDistance / 2.0f);

                // Draw the raycast
                Gizmos.color = Color.green;
                Gizmos.DrawLine(startPosition, startPosition + playerChecker.forward * maxDistance);
            }
        }*/

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, huntingRange);
    }
}
