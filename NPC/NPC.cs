using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NPC : MonoBehaviour
{
    [SerializeField]
    //protected NavMeshAgent navMeshAgent;
    protected Animator anim;
    public int health;
    [SerializeField]
    bool waiting;
    private float fleeingDistance = 10f;
    private float safeDistance = 15f;
    [SerializeField]
    protected bool isDead;

    protected Player playerController;

    protected enum NPCState
    {
        Wandering,
        Frightened,
        Attack,
        Interacting
    }
    [SerializeField]
    protected NPCState currentState;

    protected virtual void Init()
    {
       // navMeshAgent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
        playerController = FindAnyObjectByType<Player>();
        currentState = NPCState.Wandering;
    }

    protected virtual void Update()
    {
        if (!anim.GetBool("Dead") && !waiting)
        {
           /* if (navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance)
            {
                Vector3 randomPosition = RandomNavMeshPosition();
                navMeshAgent.SetDestination(randomPosition);
            }

            anim.SetFloat("Speed", Mathf.Abs(navMeshAgent.velocity.magnitude));

            if (navMeshAgent.remainingDistance <= .1f)
            {
                float waitTime = Random.Range(0.5f, 5f);
                StartCoroutine(WaitToMove(waitTime));
            }*/
        }

        if (health <= 0)
        {
            Kill();
            StopAllCoroutines();
        }
        else if (currentState == NPCState.Frightened)
        {
            UpdateFrightenedState();
        }
    }

    protected Vector3 RandomNavMeshPosition()
    {
        Vector3 randomDirection = Random.insideUnitSphere * 10f;
        randomDirection += transform.position;
        NavMeshHit hit;
        NavMesh.SamplePosition(randomDirection, out hit, 10f, NavMesh.AllAreas);
        return hit.position;
    }

    public virtual void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Kill();
        }
        else
        {
            EnterFrightenedState();
        }
    }

    protected virtual void EnterFrightenedState()
    {
        currentState = NPCState.Frightened;
        //anim.SetBool("Frightened", true);
    }

    protected virtual void ExitFrightenedState()
    {
        currentState = NPCState.Wandering;
        //anim.SetBool("Frightened", false);
    }

    protected virtual void EnterAttackState()
    {
        //navMeshAgent.isStopped = true;
        currentState = NPCState.Attack;
        anim.SetBool("Attack", true);
    }

    protected virtual void ExitAttackState()
    {
        //navMeshAgent.isStopped = false;
        currentState = NPCState.Wandering;
        anim.SetBool("Attack", false);
    }

    protected virtual void UpdateWanderingState()
    {
        // Implement logic for the wandering state
        // This method can be overridden in child classes
    }

    protected void UpdateFrightenedState()
    {
        // Calculate the direction away from the player
        Vector3 direction = transform.position - playerController.transform.position;
        direction.y = 0f; // Keep the NPC on the same plane as the player

        // Normalize the direction vector
        direction.Normalize();

        // Set the destination for the NavMeshAgent to move away from the player
        Vector3 destination = transform.position + direction * fleeingDistance;
        //navMeshAgent.SetDestination(destination);

        // Check if the NPC has reached a safe distance from the player
        if (Vector3.Distance(transform.position, playerController.transform.position) > safeDistance)
        {
            // Exit the frightened state and go back to wandering
            ExitFrightenedState();
        }
    }

    protected IEnumerator WaitToMove(float waitTime)
    {
        while (waitTime > 0)
        {
            waiting = true;
            //navMeshAgent.isStopped = true;
            waitTime -= 0.1f;
            yield return null;
        }

        if (waitTime <= 0)
        {
            //navMeshAgent.isStopped = false;
            waiting = false;
        }
    }

    public void Kill()
    {
        anim.SetBool("Dead", true);
        isDead = true;
        //navMeshAgent.enabled = false;
        BoxCollider npcCollider = GetComponent<BoxCollider>();
        if (npcCollider != null)
        {
            npcCollider.enabled = false;
        }

        Destroy(gameObject, 4f);
    }
}
