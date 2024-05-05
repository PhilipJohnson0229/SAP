using System.Text;
using UnityEngine;




#if UNITY_EDITOR
using UnityEditor;
#endif

public enum ItemType
{
    Material,
    Equipment
}


[CreateAssetMenu(fileName = "New Item Data", menuName = "Data/Item")]
public class ItemData : ScriptableObject
{
    public ItemType itemType;
    public string itemName;
    public Sprite itemIcon;
    public Mesh itemPrefab;
    public string itemId;
    public int buyerValue;
    public int sellerValue;

    [Range(0, 100)]
    public float dropChance;

    protected StringBuilder sb = new StringBuilder();

    private void OnValidate()
    {
#if UNITY_EDITOR
        //grab this item and create its itemId based on its position in the directory
        string path = AssetDatabase.GetAssetPath(this);
        //The items absolute path is used to create a unique GUID
        itemId = AssetDatabase.AssetPathToGUID(path);
#endif
    }

    public virtual string GetDescription()
    {
        return "";
    }
}
