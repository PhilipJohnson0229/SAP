using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.AI;

public class InteractableNPC : NPC
{
    [SerializeField]
    private float interactionRange = 3f; // Range for interacting with the player

    public List<Dialogue> dialogues = new List<Dialogue>();
    
    public int currentDialogueIndex = 0;

    public GameObject dialogueCamera;

    public Transform startingCamPosition;

    public bool offersMission;
    public string missionId;
    public int 
        missionAccepted, 
        missionRejected, 
        missionCompleted,
        stillWaitingOnMissionCompletion,
        heresYourReward,
        thanksAgainForYourHelp;

    public int rewardCurrencyAmount;
    public List<ItemData> rewardItems;


    private void Start()
    {
        LegendaryInit();
    }

    protected override void Init()
    {
        base.Init();

        EnterInteractingState();
    }

    protected virtual void LegendaryInit() 
    {
        Init();
    }
    protected override void Update()
    {
        LegendaryUpdate();
    }

    protected virtual void LegendaryUpdate() 
    {
        if (currentState == NPCState.Interacting)
        {
            // Set the animator's Speed parameter to 0 (Idle state)
            //anim.SetFloat("Speed", 0f);
        }
        else
        {
            // Call the base Update method for other states
            base.Update();
        }
    }

    protected virtual void EnterInteractingState()
    {
        currentState = NPCState.Interacting;
        anim.SetFloat("Speed", 0f);
    }

    protected virtual void ExitInteractingState()
    {
        currentState = NPCState.Wandering;
        anim.SetFloat("Speed", 0f);
    }
}
