using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Ice and Fire effect", menuName = "Data/Item effect/Ice and Fire")]
public class IceAndFire_Effect : ItemEffect
{
    [SerializeField] private GameObject iceAndFirePrefab;
    [SerializeField] private float travelCelocity;

    public override void ExecuteEffect(Transform _respawnPosition)
    {
        Player player = PlayerManager.instance.player;

        bool weaponArt = player.attackDetails.attackLevel == 3;

        if (weaponArt)
        {
            GameObject newIceAndFire = Instantiate(iceAndFirePrefab, player.attackCheck.position, player.transform.rotation);
            newIceAndFire.GetComponent<Rigidbody>().velocity = new Vector3(0, 0, travelCelocity);

            Destroy(newIceAndFire, 3);
        }
    }
}
