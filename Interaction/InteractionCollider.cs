using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionCollider : MonoBehaviour
{
    [SerializeField]
    DialogueManager dialogueManager;

    public LegendaryNPC legendaryNPC;

    public bool readyToInteract;

    public Transform playerPos;

    void Start()
    {
        dialogueManager = FindObjectOfType<DialogueManager>();
        //dialogueManager.SetCurrentNPC(legendaryNPC);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            readyToInteract = true;
            dialogueManager.SetCurrentNPC(legendaryNPC);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (Input.GetKeyDown(KeyCode.E) && readyToInteract)
            {
                dialogueManager.InitiateDialogue();

                if(playerPos != null)
                {
                    other.gameObject.transform.position = playerPos.position;
                }
            }
        }  
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("exiting now");
        if (other.CompareTag("Player"))
        {
            dialogueManager.SetCurrentNPC(null);

            readyToInteract = false;
        }
    }
}
