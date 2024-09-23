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
        //trail.EmitTime = 1;
    }

    public void PlayLightSound() 
    {
        AudioManager.instance.PlaySFX(2, null); // attack sound effect
    }

    #region Set Attack Movements
    public void AttackMovement() 
    {
        int comboCounter = player.Anim.GetInteger("ComboCounter");

        //sets speed and direction
        player.SetAttackVelocity(
           player.attackDetails.primaryAttackMovements[comboCounter].x,
           player.attackDetails.primaryAttackMovements[comboCounter].y,
           player.attackDetails.primaryAttackMovements[comboCounter].z,
           player.attackDetails.primaryAttackSpeeds[comboCounter]);

        //sets how long the movement lasts
        player.ActionMovement(player.attackDetails.primaryAttackTimes[comboCounter]);
    }

    public void FallingHeavyAttackMovement()
    {
       
        //sets speed and direction
        player.SetAttackVelocity(
           player.attackDetails.heavyFallingAttackMovement.x,
           player.attackDetails.heavyFallingAttackMovement.y,
           player.attackDetails.heavyFallingAttackMovement.z,
           player.attackDetails.heavyFallingAttackSpeed);

        //sets how long the movement lasts
        player.ActionMovement(player.attackDetails.heavyFallingAttackTime);
    }

    public void FallingLightAttackMovement()
    {

        //sets speed and direction
        player.SetAttackVelocity(
           player.attackDetails.lightFallingAttackMovement.x,
           player.attackDetails.lightFallingAttackMovement.y,
           player.attackDetails.lightFallingAttackMovement.z,
           player.attackDetails.lightFallingAirAttackSpeed);

        //sets how long the movement lasts
        player.ActionMovement(player.attackDetails.lightAirAttackTime);
    }

    public void HeavyAttackMovement()
    {
        int comboCounter = player.Anim.GetInteger("ComboCounter");

        //sets speed and direction
        player.SetAttackVelocity(
           player.attackDetails.heavyAttackMovements[comboCounter].x,
           player.attackDetails.heavyAttackMovements[comboCounter].y,
           player.attackDetails.heavyAttackMovements[comboCounter].z,
           player.attackDetails.heavyAttackSpeeds[comboCounter]);

        //sets how long the movement lasts
        player.ActionMovement(player.attackDetails.primaryAttackTimes[comboCounter]);
    }

    public void AshAttackMovement()
    {
        int comboCounter = player.Anim.GetInteger("ComboCounter");

        //sets speed and direction
        player.SetAttackVelocity(
           player.attackDetails.primaryAttackMovements[comboCounter].x,
           player.attackDetails.primaryAttackMovements[comboCounter].y,
           player.attackDetails.primaryAttackMovements[comboCounter].z,
           player.attackDetails.primaryAttackSpeeds[comboCounter]);

        //sets how long the movement lasts
        player.ActionMovement(player.attackDetails.primaryAttackTimes[comboCounter]);
    }

    public void AirAttackMovement()
    {
        int comboCounter = player.Anim.GetInteger("ComboCounter");

        //sets speed and direction
        player.SetAttackVelocity(
           player.attackDetails.primaryAttackMovements[comboCounter].x,
           player.attackDetails.primaryAttackMovements[comboCounter].y,
           player.attackDetails.primaryAttackMovements[comboCounter].z,
           player.attackDetails.primaryAttackSpeeds[comboCounter]);

        //sets how long the movement lasts
        player.ActionMovement(player.attackDetails.primaryAttackTimes[comboCounter]);
    }

    public void HeavyAirAttackMovement()
    {
        int comboCounter = player.Anim.GetInteger("ComboCounter");

        //sets speed and direction
        player.SetAttackVelocity(
           player.attackDetails.primaryAttackMovements[comboCounter].x,
           player.attackDetails.primaryAttackMovements[comboCounter].y,
           player.attackDetails.primaryAttackMovements[comboCounter].z,
           player.attackDetails.primaryAttackSpeeds[comboCounter]);

        //sets how long the movement lasts
        player.ActionMovement(player.attackDetails.primaryAttackTimes[comboCounter]);
    }

    public void StopMovement() {
        player.SetZeroVelocity();
    }
    #endregion
}
