using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Cinemachine;

public class DialogueManager : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public GameObject optionsPanel;
    public Button acceptButton;
    public Button declineButton;
    public Button nextButton;
    public GameObject dialogueCamera;

    [SerializeField]
    protected Dialogue currentDialogue;
    [SerializeField]
    protected LegendaryNPC currentNPC;
    protected Player playerController;

    private void Start()
    {
        nextButton.onClick.AddListener(NextDialogue);
        playerController = FindAnyObjectByType<Player>();
    }
    public virtual void InitiateDialogue()
    {
        Debug.Log("Initiating Dialogue");
        // Lock player movement
        playerController.SetZeroVelocity();
        currentNPC.dialogueCamera.SetActive(true);
        dialogueCamera = currentNPC.dialogueCamera;
        currentDialogue = currentNPC.dialogues[0];

        // Activate the dialogue panel
        dialoguePanel.SetActive(true);
        dialogueText.text = currentDialogue.message;

        // Activate the options panel if the dialogue has options
        optionsPanel.SetActive(currentDialogue.hasOptions);
        nextButton.gameObject.SetActive(!currentDialogue.hideNextButton);

        // Lock camera position
        dialogueCamera.GetComponent<CinemachineVirtualCamera>().Priority = 20; // Set the priority of the virtual camera higher than the player's camera
        PlayerManager.instance.canMove = false;
    }

    public virtual void AcceptOption()
    {
        int nextDialogueIndex = currentDialogue.acceptDialogue;
        LoadNextDialogue(nextDialogueIndex);
    }

    public virtual void DeclineOption()
    {
        int nextDialogueIndex = currentDialogue.declineDialogue;
        LoadNextDialogue(nextDialogueIndex);
    }
    public virtual void LoadNextDialogue(int index)
    {
        if (index >= 0 && index < currentNPC.dialogues.Count)
        {
            currentDialogue = currentNPC.dialogues[index];

            // Update the dialogue text
            dialogueText.text = currentDialogue.message;

            nextButton.gameObject.SetActive(!currentDialogue.hideNextButton);

            // Update the options panel visibility
            optionsPanel.SetActive(currentDialogue.hasOptions);

            if (currentDialogue.endsConversation)
            {
                Debug.Log("This one wants to stop talking");
                EndDialogue();
                return; // Return to prevent further execution of the method
            }
        }
        else
        {
            EndDialogue();
            return; // Return to prevent further execution of the method
        }
    }
    public virtual void NextDialogue()
    {
        int nextDialogueIndex = currentDialogue.nextDialogue;
        LoadNextDialogue(nextDialogueIndex);
    }

    public virtual void EndDialogue()
    {
        // Deactivate the dialogue panel
        dialoguePanel.SetActive(false);
        
        // Deactivate the options panel
        optionsPanel.SetActive(false);

        // Unlock player movement
        //playerController.SetZeroVelocity();

        // Unlock camera position
        dialogueCamera.GetComponent<CinemachineVirtualCamera>().Priority = 0; // Set the priority of the virtual camera back to the player's camera

        // Clear any references or perform other cleanup tasks
        currentDialogue = null;
        
        currentNPC.dialogueCamera.SetActive(false);

        PlayerManager.instance.canMove = true;
    }

    public virtual void SetPlayerController(Player player)
    {
        playerController = player;
    }

    public void SetCurrentNPC(LegendaryNPC npc) 
    {
        currentNPC = npc;
    }

    public Player GetPlayerController() { return playerController; }
}
