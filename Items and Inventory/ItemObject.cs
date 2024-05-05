using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemObject : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private ItemData itemData;
    [SerializeField] private Sprite icon;
    public Transform camPos;
    public Transform camTarg;

    private void Awake()
    {
        SetupItem(itemData, Vector2.zero);
    }

    private void SetupVisuals()
    {
        if (itemData == null)
            return;

        //this is a stand in here.  we need to set the 3d model of the object by grabbing it from the itemData
        GetComponent<MeshFilter>().mesh = itemData.itemPrefab;
        //icon = itemData.itemIcon;
        gameObject.name = "Item object - " + itemData.itemName;
    }


    public void SetupItem(ItemData _itemData, Vector2 _velocity)
    {
        itemData = _itemData;
        rb.velocity = _velocity;

        //SetupVisuals();
    }

    public void PickupItem()
    {
        if (!Inventory.instance.CanAddItem() && itemData.itemType == ItemType.Equipment)
        {
            rb.velocity = new Vector2(0, 7);
            PlayerManager.instance.player.fX.CreatePopUpText("Inventory is full");
            return;
        }

        AudioManager.instance.PlaySFX(18, null);
        Inventory.instance.AddItem(itemData);
        Destroy(gameObject);
    }

    public ItemData GetData() => itemData;

  /*  private void OnTriggerEnter(Collider other)
    {
        if(other.GetComponent<Player>() != null)
        {
            Debug.Log("picked up " + itemData.itemName);
            PickupItem();
        }
    }*/
}
