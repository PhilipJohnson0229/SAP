using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponHolder : MonoBehaviour
{
    public List<GameObject> weaponVisuals;
    public Dictionary<string, GameObject> weaponVisualsDictianory;
   
    void Start()
    {
        weaponVisuals = new List<GameObject>();
        weaponVisualsDictianory = new Dictionary<string, GameObject>();

        PrepareWeaponVisuals();
    }

    //Handle subscription and unsubscription to avoid memory leaks
    private void OnEnable()
    {
        Inventory.onWeaponChanged += SwitchWeaponVisual;
    }

    private void OnDisable()
    {
        if (Inventory.onWeaponChanged != null)
            Inventory.onWeaponChanged -= SwitchWeaponVisual;
    }

    private void PrepareWeaponVisuals()
    {
        Debug.Log("Building the dictionary");
        foreach (Transform weapon in this.transform)
        {
            weaponVisuals.Add(weapon.gameObject);
            weaponVisualsDictianory.Add(weapon.gameObject.name, weapon.gameObject);
        }
    }

    private void SwitchWeaponVisual(ItemData_Equipment newEquipment)
    {
        //search the dictionary for gameobject by name and if match, activate
        foreach (KeyValuePair<string, GameObject> equipment in weaponVisualsDictianory)
        {
            //weaponVisualName is being compared to the name of the gameobject
            if (newEquipment.weaponVisualName == equipment.Key)
            {
                //turn off all gameobjects in list
                foreach (GameObject weapon in weaponVisuals)
                {
                    weapon.SetActive(false);
                }

                //set the found match to active so we can see the weapon
                equipment.Value.gameObject.SetActive(true);
            }
        }
    }

}
