using UnityEngine;
using UnityEngine.AI;

public class PedestrianNPC : NPC
{
    // Add any specific properties or fields for pedestrian NPCs

    private void Awake()
    {
        Init();
    }

    protected override void UpdateWanderingState()
    {
        //anim.SetFloat("Speed", Mathf.Abs(navMeshAgent.velocity.magnitude) * 0.5f);

        base.UpdateWanderingState();
    }
}
