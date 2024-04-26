using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class Crystal_Skill_Controller : MonoBehaviour
{
    private Animator anim => GetComponent<Animator>();
    private SphereCollider cd => GetComponent<SphereCollider>();
    private Player player;

    private float crystalExistTimer;


    private bool canExplode;
    private bool canMove;
    private float moveSpeed;

    private bool canGrow;
    private bool hasExploded;
    private float growSpeed = 5;

    public GameObject explosionPrefab;

    private Transform closestTarget;
    [SerializeField] private LayerMask whatIsEnemy;
    [SerializeField] private bool switchedPlaces = false;
    public void SetupCrystal(float _crystalDuration, bool _canExplode, bool _canMove, float _moveSpeed, Transform _closestTarget, Player _player)
    {
        player = _player;
        crystalExistTimer = _crystalDuration;
        canExplode = _canExplode;
        canMove = _canMove;
        moveSpeed = _moveSpeed;
        closestTarget = _closestTarget;
    }

    public void ChooseRandomEnemy()
    {
        float radius = SkillManager.instance.blackhole.GetBlackholeRadius();

        Collider[] colliders = Physics.OverlapSphere(transform.position, radius, whatIsEnemy);

        if (colliders.Length > 0)
            closestTarget = colliders[Random.Range(0, colliders.Length)].transform;
    }


    private void Update()
    {
        crystalExistTimer -= Time.deltaTime;

        if (crystalExistTimer < 0)
        {
            FinishCrystal();

        }

        if (canMove)
        {
            if (closestTarget == null)
                return;

            transform.position = Vector3.MoveTowards(transform.position, closestTarget.position, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, closestTarget.position) < 1)
            {
                FinishCrystal();
                canMove = false;
            }
        }

        if (canGrow)
            transform.localScale = Vector3.Lerp(transform.localScale, new Vector3(3, 3), growSpeed * Time.deltaTime);
    }

    private void AnimationExplodeEvent()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, cd.radius);

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {

                hit.GetComponent<Entity>().SetupKnockbackDir(transform);
                player.Stats.DoMagicalDamage(hit.GetComponent<CharacterStats>());


                ItemData_Equipment equipedAmulet = Inventory.instance.GetEquipment(EquipmentType.Amulet);

                if (equipedAmulet != null)
                    equipedAmulet.Effect(hit.transform);
            }
        }
    }

    public void FinishCrystal()
    {
        if (canExplode)
        {
            canGrow = true;
            //anim.SetTrigger("Explode");
            if (!hasExploded) 
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
                AnimationExplodeEvent();
                hasExploded= true;
                StartCoroutine(ExplosionRoutine());
            }
           
        }
        else
            SelfDestroy();
    }

    public void SelfDestroy() => Destroy(gameObject);

    IEnumerator ExplosionRoutine()
    {
        yield return new WaitForSeconds(2f);

        SelfDestroy();
    }

    public bool GetSwitchedPlaces() => switchedPlaces;

    public void FlagSwitchedPlaces()
    {
        switchedPlaces = true;
    }
}
