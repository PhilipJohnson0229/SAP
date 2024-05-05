using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "New Mission", menuName = "Mission")]
public class Mission : ScriptableObject
{
    public string missionId;
    public string title;
    public bool isCompleted;
    public bool isAccepted;
    public bool rewardGiven;

    public void MarkCompleted()
    {
        if(!isAccepted)
            return;

        if (!isCompleted)
            isAccepted = false;
            isCompleted = true;
        AudioManager.instance.PlaySFX(36, null);
        Debug.Log("Mission Completed: " + title);
        // Perform any additional actions when the mission is completed
    }

    private void OnValidate()
    {
#if UNITY_EDITOR
        //grab this item and create its itemId based on its position in the directory
        string path = AssetDatabase.GetAssetPath(this);
        //The items absolute path is used to create a unique GUID
        missionId = AssetDatabase.AssetPathToGUID(path);
#endif
    }
}
