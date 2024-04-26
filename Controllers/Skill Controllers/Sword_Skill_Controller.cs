using System.Collections.Generic;
using UnityEngine;

public class Sword_Skill_Controller : MonoBehaviour
{
    private Animator anim;
    private Rigidbody rb;
    private SphereCollider cd;
    private Player player;
    public CustomGravity cg { get; private set; }

    [SerializeField]
    private Transform modelDirection;

    private bool canRotate = true;
    private bool isReturning;


    private float freezeTimeDuration;
    private float returnSpeed = 12;

    [Header("Pierce info")]
    private float pierceAmount;

    [Header("Bounce info")]
    private float bounceSpeed;
    [SerializeField]
    private bool isBouncing;
    private int bounceAmount;
    [SerializeField]
    private List<Transform> enemyTarget;
    private int targetIndex;

    [Header("Spin info")]
    private float maxTravelDistance;
    private float spinDuration;
    private float spinTimer;
    private bool wasStopped;
    private bool isSpinning;

    private float hitTimer;
    private float hitCooldown;

    private float spinDirection;

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody>();
        cd = GetComponent<SphereCollider>();
        cg = GetComponent<CustomGravity>();
    }

    private void DestroyMe()
    {
        Destroy(gameObject);
    }

    public void SetupSword(Vector3 _dir, float _gravityScale, Player _player, float _freezeTimeDuration, float _returnSpeed, float _maxTravelDistance)
    {
        player = _player;
        freezeTimeDuration = _freezeTimeDuration;
        maxTravelDistance = _maxTravelDistance;
        returnSpeed = _returnSpeed;

        rb.velocity = _dir;
        cg.gravityScale = _gravityScale;

        if (pierceAmount <= 0)
            anim.SetBool("Rotation", true);


        spinDirection = Mathf.Clamp(rb.velocity.x, -1, 1);

        Invoke("DestroyMe", 5);
    }

    public void SetupBounce(bool _isBouncing, int _amountOfBounces, float _bounceSpeed, float _maxTravelDistance)
    {
        isBouncing = _isBouncing;
        bounceAmount = _amountOfBounces;
        bounceSpeed = _bounceSpeed;
        maxTravelDistance = _maxTravelDistance;

        enemyTarget = new List<Transform>();
    }

    public void SetupPierce(int _pierceAmount, float _maxTravelDistance)
    {
        pierceAmount = _pierceAmount;
        maxTravelDistance= _maxTravelDistance;
    }

    public void SetupSpin(bool _isSpinning, float _maxTravelDistance, float _spinDuration, float _hitCooldown)
    {
        isSpinning = _isSpinning;
        maxTravelDistance = _maxTravelDistance;
        spinDuration = _spinDuration;
        hitCooldown = _hitCooldown;
    }

    public void ReturnSword()
    {
        rb.constraints = RigidbodyConstraints.FreezeAll;
        //rb.isKinematic = false;
        transform.parent = null;
        isReturning = true;


        //sword.skill.setcooldown;
    }

    private void Update()
    {
        if (canRotate)
            transform.right = rb.velocity;


        /*if (isReturning)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.transform.position, returnSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, player.transform.position) < 1)
                player.CatchTheSword();
        }

        if (Vector3.Distance(transform.position, player.transform.position) > maxTravelDistance)
        {
            isReturning = true;
        }*/

        BounceLogic();
        SpinLogic();
    }

    private void FixedUpdate()
    {
        cg.Tick();
    }

    private void SpinLogic()
    {
        if (isSpinning)
        {
           
            if (Vector3.Distance(player.transform.position, transform.position) > maxTravelDistance && !wasStopped)
            {
                StopWhenSpinning();
            }

            if (wasStopped)
            {
                spinTimer -= Time.deltaTime;

                transform.position = Vector3.MoveTowards(transform.position, new Vector3(transform.position.x + spinDirection, transform.position.y, 0), 1.5f * Time.deltaTime);

                if (spinTimer < 0)
                {
                    isReturning = true;
                    isSpinning = false;
                }


                hitTimer -= Time.deltaTime;

                if (hitTimer < 0)
                {
                    hitTimer = hitCooldown;

                    Collider[] colliders = Physics.OverlapSphere(transform.position, 1);

                    foreach (var hit in colliders)
                    {
                        if (hit.GetComponent<Enemy>() != null)
                        {
                            SwordSkillDamage(hit.GetComponent<Enemy>());
                        }     
                    }
                }
            }
        }
    }

    private void StopWhenSpinning()
    {
        wasStopped = true;
        rb.constraints = RigidbodyConstraints.FreezePosition;
        spinTimer = spinDuration;
    }

    private void BounceLogic()
    {
        if (isBouncing && enemyTarget.Count > 0)
        {
            transform.position = Vector2.MoveTowards(transform.position, enemyTarget[targetIndex].position, bounceSpeed * Time.deltaTime);

            if (Vector2.Distance(transform.position, enemyTarget[targetIndex].position) < .1f)
            {

                SwordSkillDamage(enemyTarget[targetIndex].GetComponent<Enemy>());

                targetIndex++;
                bounceAmount--;

                if (bounceAmount <= 0)
                {
                    isBouncing = false;
                    isReturning = true;
                }

                if (targetIndex >= enemyTarget.Count)
                    targetIndex = 0;
            }

           
        }

        /*if (Vector2.Distance(player.transform.position, transform.position) > maxTravelDistance)
        {
           isReturning = true;
        }*/
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (isReturning)
            return;

        if (collision.GetComponent<Enemy>() != null)
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            SwordSkillDamage(enemy);
        }

        SetupTargetsForBounce(collision);

        StuckInto(collision);
    }

    private void SwordSkillDamage(Enemy enemy)
    {
        EnemyStats enemyStats = enemy.GetComponent<EnemyStats>();

        //player.stats.DoDamage(enemyStats);

        /*if (player.skill.sword.timeStopUnlocked)
            enemy.FreezeTimeFor(freezeTimeDuration);

        if (player.skill.sword.vulnerableUnlocked)
            enemyStats.MakeVulnerableFor(freezeTimeDuration);*/



        ItemData_Equipment equipedAmulet = Inventory.instance.GetEquipment(EquipmentType.Amulet);

        if (equipedAmulet != null)
            equipedAmulet.Effect(enemy.transform);
    }

    private void SetupTargetsForBounce(Collider collision)
    {
        
        if (collision.GetComponent<Enemy>() != null)
        {
           
            if (isBouncing && enemyTarget.Count <= 0)
            {
               
                Collider[] colliders = Physics.OverlapSphere(transform.position, 5);
              
                foreach (var hit in colliders)
                {
                    
                    if (hit.GetComponent<Enemy>() != null)
                    {
                        enemyTarget.Add(hit.transform);
                    }
                }
            }
        }
    }

    private void StuckInto(Collider collision)
    {
        if (pierceAmount > 0 && collision.GetComponent<Enemy>() != null)
        {
            pierceAmount--;
            return;
        }


        if (isSpinning)
        {
            StopWhenSpinning();
            return;
        }

        canRotate = false;
        cd.enabled = false;

        rb.isKinematic = true;
        rb.constraints = RigidbodyConstraints.FreezeAll;
        //GetComponentInChildren<ParticleSystem>().Play();

        if (isBouncing && enemyTarget.Count > 0)
            return;


        anim.SetBool("Rotation", false);
        transform.parent = collision.transform;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 1);
    }
}
