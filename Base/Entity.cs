using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Entity : MonoBehaviour
{
    #region Main Components
    public Rigidbody Rigid { get; private set; }
    public Animator Anim { get; private set; }
    public EntityFX Fx { get; private set; }
    public CustomGravity gravity { get; private set; }
    public CharacterStats Stats { get; private set; }
    public CapsuleCollider cd { get; private set; }
    public NavMeshAgent Nav { get; private set; }
    #endregion

    [Header("Collision Checks")]
    public Transform attackCheck;
    public float attackCheckRadius;
    public bool isGrounded;
    public bool isWallDetected;
    [SerializeField] protected LayerMask whatIsGround;
    [SerializeField] protected float groundCheckDistance;
    [SerializeField] protected Transform groundCheck;
    [SerializeField] protected float wallCheckDistance;
    [SerializeField] protected Transform wallCheck;

    [Header("Rotation")]
    [SerializeField] protected bool facingLeft = false;
    [SerializeField] protected Transform playerModel;
    [SerializeField] protected Vector3 direction; //This value is meant for AI entities
    [SerializeField] protected Vector3 facing; //This value is used by the player
    public int facingDir = 1; //This value is meant for AI entities

    [Header("Knockback info")]
    [SerializeField] protected Vector3 knockbackPower = new Vector3(7, 12, 0);
    [SerializeField] protected Vector3 knockbackOffset = new Vector3(.5f, 2, 0);
    [SerializeField] protected float knockbackDuration = .07f;
    [SerializeField] protected bool isKnocked;

    public Vector3 knockbackDir;

    protected virtual void Awake()
    {
    }

    protected virtual void Start()
    {
        Anim = GetComponentInChildren<Animator>();
        Rigid = GetComponent<Rigidbody>();
        Fx = GetComponent<EntityFX>();
        Nav = GetComponent<NavMeshAgent>();
        gravity = GetComponent<CustomGravity>();
        Stats = GetComponent<CharacterStats>();
        cd = GetComponent<CapsuleCollider>();
    }

    protected virtual void Update()
    {
        
    }

    protected virtual void FixedUpdate() 
    {
       /* if (!IsGroundDetected())
        {
            gravity.Tick();
        }*/
    }

    public virtual void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {

    }

    protected virtual void ReturnDefaultSpeed()
    {
        Anim.speed = 1;
    }

    public virtual void DamageImpact() => StartCoroutine("HitKnockback");

    public virtual void SetupKnockbackDir(Transform _damageDirection)
    {
        // Calculate the direction from the entity to the damage source
        Vector3 directionToDamageSource = (_damageDirection.position - transform.position).normalized;

        // Set the knockback direction to be opposite of the direction to the damage source
        knockbackDir = -directionToDamageSource;
    }

    public void SetupKnockbackPower(Vector3 _knockbackDir) => knockbackDir = _knockbackDir;

    protected virtual IEnumerator HitKnockback()
    {
        isKnocked = true;
        bool isEnemy = Nav;
        if (isEnemy)
        {
            //now we know that this is an enemy
            RigidbodyConstraints modifiedConstraints = Rigid.constraints & ~(RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ);
            Rigid.constraints = modifiedConstraints;
        }

        // Calculate the knockback velocity using the knockback direction and power
        Vector3 knockbackVelocity = new Vector3(
            knockbackPower.x * knockbackDir.x,
            knockbackPower.y * knockbackDir.y,
            knockbackPower.z * knockbackDir.z
        );

        // Apply the knockback velocity to the rigidbody
        Rigid.velocity = knockbackVelocity;

        yield return new WaitForSeconds(knockbackDuration);

        isKnocked = false;

        //Because were an enemy we need to reset the constraints
        if (isEnemy)
        {
            // Re-enable constraints to lock X and Z positions
            Rigid.constraints |= RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ;
        }
        SetupZeroKnockbackDir();
    }

    protected virtual void SetupZeroKnockbackDir()
    {

    }

    #region Velocity
    public void SetVelocity(float xVelocity, float yVelocity)
    {
        if (isKnocked)
            return;

        Rigid.velocity = new Vector3(xVelocity, yVelocity, 0);
    }

    public void SetZeroVelocity()
    {
        if (isKnocked)
            return;

        Rigid.velocity = new Vector3(0f, 0f, 0f);
    }
    #endregion

    public bool IsGroundDetected() => Physics.Raycast(groundCheck.position, Vector3.down, groundCheckDistance, whatIsGround);

    public bool IsWallDetected() => Physics.Raycast(wallCheck.position, wallCheck.forward, wallCheckDistance, whatIsGround);

    public void SetAttackVelocity(float xVelocity, float yVelocity, float zVelocity, float speed)
    {
        if (isKnocked)
            return;
        // Get the dash direction based on player's forward vector
        Vector3 offset = new Vector3(xVelocity, yVelocity, zVelocity);

        // Transform the local direction to world space
        Vector3 worldDirection = transform.TransformDirection(offset);

        // Set velocity based on dash direction
        // Apply velocity using AddForce
        Rigid.AddForce(worldDirection.normalized * speed, ForceMode.VelocityChange);
    }

    public virtual void Die()
    {

    }

    protected virtual void OnDrawGizmos()
    {
        Vector3 Pos = groundCheck.position + (-transform.up * groundCheckDistance);
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(groundCheck.position, Pos + (-transform.up * groundCheckDistance));

        Vector3 Pos2 = wallCheck.position + (wallCheck.forward * wallCheckDistance);
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(wallCheck.position, Pos2 + (wallCheck.forward * wallCheckDistance));
    }
}
