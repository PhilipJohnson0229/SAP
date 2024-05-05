using UnityEngine;

[CreateAssetMenu(fileName = "New Dialogue", menuName = "Dialogue")]
public class Dialogue : ScriptableObject
{
    public string message;

    public int nextDialogue, alternateDialogue;

    public int acceptDialogue, declineDialogue;

    public bool hasOptions, endsConversation, hideNextButton, offersMission;

    public string acceptMethod, declineMethod;
}