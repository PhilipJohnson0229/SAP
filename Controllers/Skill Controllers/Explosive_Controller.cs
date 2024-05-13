using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosive_Controller : MonoBehaviour
{
    private Animator anim;
    private CharacterStats myStats;
    private float growSpeed = 15;
    private float maxSize = 6;
    private float explosionRadius;

    private bool canGrow = true;

    private void Update()
    {
        if(canGrow)
            transform.localScale = Vector3.Lerp(transform.localScale, new Vector3(maxSize, maxSize), growSpeed * Time.deltaTime);

        if (maxSize - transform.localScale.x < .5f)
        {
            canGrow = false;
            anim.SetTrigger("Explode");
        }

    }


    public void SetupExplosive(CharacterStats _myStats,float _growSpeed,float _maxSize,float _radius)
    {
        anim= GetComponent<Animator>();

        myStats= _myStats;
        growSpeed= _growSpeed;
        maxSize= _maxSize;
        explosionRadius = _radius;
    }

    private void AnimationExplodeEvent()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);

        foreach (var hit in colliders)
        {
            Debug.Log(hit.name + " was caught in the explosion");
            if (hit.GetComponent<CharacterStats>() != null)
            {

                hit.GetComponent<Entity>().SetupKnockbackDir(transform);
                myStats.DoDamage(hit.GetComponent<CharacterStats>());


                hit.GetComponent<Player>()?.fX.ScreenShake(new Vector3(2, 2));
            }
        }
    }

    private void SelfDestroy() => Destroy(gameObject);
}
