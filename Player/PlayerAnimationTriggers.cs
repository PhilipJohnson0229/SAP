using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationTriggers : MonoBehaviour
{
    //This is shorthand to grab the component
    [SerializeField] private Player player => GetComponentInParent<Player>();
    [SerializeField] private PlayerVisual Visual => GetComponentInParent<PlayerVisual>();
    
    [SerializeField]
    MeleeWeaponTrail trail;
    public void AnimationTrigger()
    {
        player.AnimationTrigger();
    }

    private void AttackTrigger()
    {
        //We will capture all colliders in one frame that are within the sphere
        Collider[] colliders = Physics.OverlapSphere(player.attackCheck.position, player.attackCheckRadius);

        foreach (var hit in colliders)
        {
            if ((hit.GetComponent<Enemy>() != null))
            {
                EnemyStats _target = hit.GetComponent<EnemyStats>();

                if (_target != null)
                {
                    player.Stats.DoDamage(_target);
                }
            }
        }
    }

    private void HeavyAttackTrigger()
    {
        //We will capture all colliders in one frame that are within the sphere
        Collider[] colliders = Physics.OverlapSphere(player.attackCheck.position, player.attackCheckRadius);

        foreach (var hit in colliders)
        {
            if ((hit.GetComponent<Enemy>() != null))
            {
                EnemyStats _target = hit.GetComponent<EnemyStats>();

                if (_target != null)
                {
                    player.Stats.DoHeavyDamage(_target);
                }
            }
        }
    }

    public void WeaponEffect()
    {
        ItemData_Equipment weaponData = Inventory.instance.GetEquipment(EquipmentType.Weapon);
        Debug.Log("Trying to execute the weapon effect");
        if (weaponData != null)
            weaponData.Effect(null);
    }

    public void WeaoponArt()
    {
        ItemData_Equipment weaponData = Inventory.instance.GetEquipment(EquipmentType.Weapon);
        Debug.Log("Trying to execute the weapon effect");
        if (weaponData != null)
            weaponData.Effect(player.attackCheck);
    }

    public void Step()
    {
        Visual.Step();
    }

    public void LightStep()
    {
        Visual.LightStep();
    }

    public void EmitWeaponTrail()
    {
        trail.Emit = true;
    }

    public void MuteTrail()
    {
        trail.Emit = false;
    }

    public void AttackMovement() 
    {
        int comboCounter = player.Anim.GetInteger("ComboCounter");

        player.SetAttackVelocity(
           player.attackDetails.primaryAttackMovements[comboCounter].x,
           player.attackDetails.primaryAttackMovements[comboCounter].y,
           player.attackDetails.primaryAttackMovements[comboCounter].z,
           player.attackDetails.primaryAttackSpeeds[comboCounter]);

        player.ActionMovement(player.attackDetails.primaryAttackTimes[comboCounter]);
    }

}
