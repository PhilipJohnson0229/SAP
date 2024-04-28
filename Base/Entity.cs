using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
    #region Main Components
    public Rigidbody rb { get; private set; }
    public Animator anim { get; private set; }
    public EntityFX fX { get; private set; }
    //public CustomGravity gravity { get; private set; }
    public CharacterStats stats { get; private set; }
    public CapsuleCollider cd { get; private set; }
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
    protected bool isKnocked;
    public int knockbackDir { get; private set; }

    protected virtual void Awake()
    {
    }

    public virtual void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {

    }

    protected virtual void ReturnDefaultSpeed()
    {
        anim.speed = 1;
    }


    protected virtual void Start()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody>();
        fX = GetComponent<EntityFX>();
        //gravity = GetComponent<CustomGravity>();
        stats = GetComponent<CharacterStats>();
        cd = GetComponent<CapsuleCollider>();
    }

    protected virtual void Update()
    {
        //CollisionChecks();
    }

    protected virtual void FixedUpdate() 
    {
       
    }

    public virtual void DamageImpact() => StartCoroutine("HitKnockback");

    public virtual void SetupKnockbackDir(Transform _damageDirection)
    {
        if (_damageDirection.position.x > transform.position.x)
            knockbackDir = -1;
        else if (_damageDirection.position.x < transform.position.x)
            knockbackDir = 1;
    }

    public void SetupKnockbackPower(Vector2 _knockbackpower) => knockbackPower = _knockbackpower;
    protected virtual IEnumerator HitKnockback()
    {
        isKnocked = true;

        float xOffset = Random.Range(knockbackOffset.x, knockbackOffset.y);

        if (knockbackPower.x > 0 || knockbackPower.y > 0) // This line makes player immune to freeze effect when he takes hit
            rb.velocity = new Vector2((knockbackPower.x + xOffset) * knockbackDir, knockbackPower.y);

        yield return new WaitForSeconds(knockbackDuration);
        isKnocked = false;
        SetupZeroKnockbackPower();
    }

    protected virtual void SetupZeroKnockbackPower()
    {

    }

    #region Velocity
    public void SetVelocity(float xVelocity, float yVelocity)
    {
        if (isKnocked)
            return;

        rb.velocity = new Vector3(xVelocity, yVelocity, 0);
    }

    public void SetZeroVelocity()
    {
        if (isKnocked)
            return;

        rb.velocity = new Vector3(0f, 0f, 0f);
    }
    #endregion

    public bool IsGroundDetected() => Physics.Raycast(groundCheck.position, Vector3.down, groundCheckDistance, whatIsGround);

    public bool IsWallDetected() => Physics.Raycast(wallCheck.position, wallCheck.forward, wallCheckDistance, whatIsGround);

    protected virtual void OnDrawGizmos()
    {
        Vector3 Pos = groundCheck.position + (-transform.up * groundCheckDistance);
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(groundCheck.position, Pos + (-transform.up * groundCheckDistance));

        Vector3 Pos2 = wallCheck.position + (wallCheck.forward * wallCheckDistance);
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(wallCheck.position, Pos2 + (wallCheck.forward * wallCheckDistance));
    }

    public Transform GetPlayerModel()
    {
        return playerModel;
    }

    public virtual void Die()
    {

    }
}
