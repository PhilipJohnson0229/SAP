using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class ShopKeeperNPC : InteractableNPC
{
    private void Start()
    {
        base.LegendaryInit();
    }
    protected override void LegendaryUpdate()
    {
        base.LegendaryUpdate();
        if (currentState == NPCState.Interacting)
        {
            // Set the animator's Speed parameter to 0 (Idle state)
            anim.SetFloat("Speed", 0f);

            // Perform additional logic for the interaction state
            // Display dialogue text, play audio files, etc.

            // ...
        }
    }

    

}
