using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Cinemachine;
using Unity.VisualScripting;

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
    protected InteractableNPC currentNPC;
    public UI ui;

    private void Start()
    {
        nextButton.onClick.AddListener(()=> NextDialogue());
    }

    public virtual void InitiateDialogue()
    {
        Debug.Log("Initiating Dialogue");
        // Lock player movement
        PlayerManager.instance.canMove = false;
        currentNPC.dialogueCamera.SetActive(true);
        dialogueCamera = currentNPC.dialogueCamera;
        currentDialogue = currentNPC.dialogues[0];

        // Activate the dialogue panel
        dialoguePanel.SetActive(true);
        ui.inGameUI.SetActive(false);
        dialogueText.text = currentDialogue.message;

        // Activate the options panel if the dialogue has options
        optionsPanel.SetActive(currentDialogue.hasOptions);
        nextButton.gameObject.SetActive(!currentDialogue.hideNextButton);

        if (currentDialogue.hasOptions)
        {
            // Display options panel
            optionsPanel.SetActive(true);
            acceptButton.onClick.RemoveAllListeners();
            declineButton.onClick.RemoveAllListeners();

            acceptButton.onClick.AddListener(() => AcceptOption(currentDialogue));
            declineButton.onClick.AddListener(() => DeclineOption(currentDialogue));
        }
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
        currentDialogue = currentNPC.dialogues[index];

        //check the mission to see if we have already met conditions
        if (currentDialogue.offersMission)
        {
            if (MissionAccepted())
            {
                currentDialogue = currentNPC.dialogues[currentNPC.stillWaitingOnMissionCompletion];
            }
            else if (RewardGiven())
            {
                currentDialogue = currentNPC.dialogues[currentNPC.thanksAgainForYourHelp];
            }else if(!RewardGiven() && MissionCompleted())
            {
                currentDialogue = currentNPC.dialogues[currentNPC.missionCompleted];
            }
        }

        // Update the dialogue text
        dialogueText.text = currentDialogue.message;

        nextButton.gameObject.SetActive(!currentDialogue.hideNextButton);

        if (currentDialogue.hasOptions)
        {
            // Display options panel
            optionsPanel.SetActive(true);
            acceptButton.onClick.RemoveAllListeners();
            declineButton.onClick.RemoveAllListeners();

            acceptButton.onClick.AddListener(() => AcceptOption(currentDialogue));
            declineButton.onClick.AddListener(() => DeclineOption(currentDialogue));
        }

        // Update the options panel visibility
        optionsPanel.SetActive(currentDialogue.hasOptions);

        if (currentDialogue.endsConversation)
        {
            Debug.Log("This one wants to stop talking");
            EndDialogue();
            return; // Return to prevent further execution of the method
        }
    }

    protected virtual void AcceptOption(Dialogue dialogue)
    {
        // Trigger the accept method specified in the dialogue
        if (!string.IsNullOrEmpty(dialogue.acceptMethod))
        {
            gameObject.SendMessage(dialogue.acceptMethod);
        }

        AudioManager.instance.PlaySFX(7, null);
    }

    protected virtual void DeclineOption(Dialogue dialogue)
    {
        // Trigger the decline method specified in the dialogue
        if (!string.IsNullOrEmpty(dialogue.declineMethod))
        {
            gameObject.SendMessage(dialogue.declineMethod);
        }
        else
        {
            EndDialogue();
        }

        AudioManager.instance.PlaySFX(7, null);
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

        // Unlock camera position
        dialogueCamera.GetComponent<CinemachineVirtualCamera>().Priority = 0; // Set the priority of the virtual camera back to the player's camera

        // Clear any references or perform other cleanup tasks
        currentDialogue = null;

        dialogueCamera.gameObject.GetComponent<CinemachineVirtualCamera>().LookAt = null;
        dialogueCamera.transform.position = currentNPC.startingCamPosition.position;
        dialogueCamera.transform.rotation = currentNPC.startingCamPosition.rotation;

        PlayerManager.instance.player.Cam.ResetCamPos();

        currentNPC.dialogueCamera.SetActive(false);

        ui.inGameUI.SetActive(true);
        PlayerManager.instance.canMove = true;
    }

    public void SetCurrentNPC(InteractableNPC npc) 
    {
        currentNPC = npc;
    }

    public bool MissionCompleted()
    {
        return MissionManager.instance.GetMission(currentNPC.missionId).isCompleted;
    }

    public bool MissionAccepted()
    {
        return MissionManager.instance.GetMission(currentNPC.missionId).isAccepted;
    }

    public bool RewardGiven()
    {
        return MissionManager.instance.GetMission(currentNPC.missionId).rewardGiven;
    }

    public void AcceptMission()
    {
        LoadNextDialogue(currentNPC.missionAccepted);
        MissionManager.instance.GetMission(currentNPC.missionId).isAccepted = true;
    }

    public void RejectMission()
    {
        LoadNextDialogue(currentNPC.missionRejected);
    }

    public void RewardPlayer()
    {
        LoadNextDialogue(currentNPC.heresYourReward);
        MissionManager.instance.GetMission(currentNPC.missionId).rewardGiven = true;
        PlayerManager.instance.currency += currentNPC.rewardCurrencyAmount;

        foreach (ItemData reward in currentNPC.rewardItems)
        {
            Inventory.instance.AddItem(reward);
        }
    }
}
