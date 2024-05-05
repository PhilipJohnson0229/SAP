using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionCollider : MonoBehaviour
{
    public InteractableNPC legendaryNPC;

    public bool readyToInteract;

    public Transform playerPos;

    public DialogueManager manager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            readyToInteract = true;
            manager.SetCurrentNPC(legendaryNPC);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.GetComponent<Player>())
        {
            if (Input.GetKeyDown(KeyCode.E) && readyToInteract)
            {
                manager.InitiateDialogue();

                if(playerPos != null)
                {
                    PlayerManager.instance.player.transform.position = playerPos.position;
                    PlayerManager.instance.player.transform.rotation = playerPos.rotation;
                }
            }
        }  
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("exiting now");
        if (other.CompareTag("Player"))
        {
            manager.SetCurrentNPC(null);

            readyToInteract = false;
        }
    }
}
