using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow_Controller : MonoBehaviour
{

    [SerializeField] private int damage;
    [SerializeField] private string targetLayerName = "Player";


    [SerializeField] private float zVelocity;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Vector3 initialVelocity;

    [SerializeField] private bool canMove = true;
    [SerializeField] private bool flipped;

    [SerializeField]private CharacterStats stats;

    private void FixedUpdate()
    {
        if(canMove)
            rb.AddForce(transform.forward * zVelocity, ForceMode.VelocityChange);
    }

    public void SetupArrow(float _speed, CharacterStats _stats)
    {
        zVelocity = _speed;
        stats = _stats;
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.GetComponent<CharacterStats>()?.isInvincible == true)
            return;

        if (collision.gameObject.layer == LayerMask.NameToLayer(targetLayerName))
        {

            //collision.GetComponent<CharacterStats>()?.TakeDamage(damage);


            stats.DoDamage(collision.GetComponent<CharacterStats>());

            if (targetLayerName == "Enemy")
                Destroy(gameObject);

            StuckInto(collision);
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Default"))
            StuckInto(collision);
    }

    private void StuckInto(Collider collision)
    {
        GetComponentInChildren<ParticleSystem>().Stop();
        GetComponent<CapsuleCollider>().enabled = false;
        canMove = false;
        rb.isKinematic = true;
        rb.constraints = RigidbodyConstraints.FreezeAll;
        transform.parent = collision.transform;

        Destroy(gameObject, Random.Range(5, 7));
    }

    public void FlipArrow()
    {
        if (flipped)
            return;


        zVelocity = zVelocity * -1;
        flipped = true;
        transform.Rotate(0, 180, 0);
        targetLayerName = "Enemy";
    }
}
