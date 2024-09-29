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
           player.attackDetails.swordLightGroundAttacks[comboCounter].attackDirection.x,
           player.attackDetails.swordLightGroundAttacks[comboCounter].attackDirection.y,
           player.attackDetails.swordLightGroundAttacks[comboCounter].attackDirection.z,
           player.attackDetails.swordLightGroundAttacks[comboCounter].attackSpeed);

        //sets how long the movement lasts
        player.ActionMovement(player.attackDetails.swordLightGroundAttacks[comboCounter].attackSpeed);
    }

    public void FallingHeavyAttackMovement()
    {

        //sets speed and direction
        player.SetAttackVelocity(
           player.attackDetails.swordFallingHeavy.attackDirection.x,
           player.attackDetails.swordFallingHeavy.attackDirection.y,
           player.attackDetails.swordFallingHeavy.attackDirection.z,
           player.attackDetails.swordFallingHeavy.attackSpeed);

        //sets how long the movement lasts
        player.ActionMovement(player.attackDetails.swordFallingLight.attackTime);
    }

    public void FallingLightAttackMovement()
    {

        //sets speed and direction
        player.SetAttackVelocity(
           player.attackDetails.swordFallingLight.attackDirection.x,
           player.attackDetails.swordFallingLight.attackDirection.y,
           player.attackDetails.swordFallingLight.attackDirection.z,
           player.attackDetails.swordFallingLight.attackSpeed);

        //sets how long the movement lasts
        player.ActionMovement(player.attackDetails.swordFallingLight.attackTime);
    }

    public void HeavyAttackMovement()
    {
        int comboCounter = player.Anim.GetInteger("HeavyComboCounter");

        //sets speed and direction
        player.SetAttackVelocity(
           player.attackDetails.swordHeavyGroundAttacks[comboCounter].attackDirection.x,
           player.attackDetails.swordHeavyGroundAttacks[comboCounter].attackDirection.y,
           player.attackDetails.swordHeavyGroundAttacks[comboCounter].attackDirection.z,
           player.attackDetails.swordHeavyGroundAttacks[comboCounter].attackSpeed);

        //sets how long the movement lasts
        player.ActionMovement(player.attackDetails.swordHeavyGroundAttacks[comboCounter].attackTime);
    }

    public void AshAttackMovement()
    {
        int comboCounter = player.Anim.GetInteger("ComboCounter");

        //sets speed and direction
        player.SetAttackVelocity(
           player.attackDetails.swordWeaponArtGrounded.attackDirection.x,
           player.attackDetails.swordWeaponArtGrounded.attackDirection.y,
           player.attackDetails.swordWeaponArtGrounded.attackDirection.z,
           player.attackDetails.swordWeaponArtGrounded.attackSpeed);

        //sets how long the movement lasts
        player.ActionMovement(player.attackDetails.swordWeaponArtGrounded.attackTime);
    }

    public void AirAttackMovement()
    {
        int comboCounter = player.Anim.GetInteger("ComboCounter");

        //sets speed and direction
        player.SetAttackVelocity(
           player.attackDetails.swordLightAirAttacks[comboCounter].attackDirection.x,
           player.attackDetails.swordLightAirAttacks[comboCounter].attackDirection.y,
           player.attackDetails.swordLightAirAttacks[comboCounter].attackDirection.z,
           player.attackDetails.swordLightAirAttacks[comboCounter].attackSpeed);

        //sets how long the movement lasts
        player.ActionMovement(player.attackDetails.swordLightAirAttacks[comboCounter].attackSpeed);
    }

    public void HeavyAirAttackMovement()
    {
        int comboCounter = player.Anim.GetInteger("ComboCounter");

        //sets speed and direction
        player.SetAttackVelocity(
           player.attackDetails.swordHeavyGroundAttacks[comboCounter].attackDirection.x,
           player.attackDetails.swordHeavyGroundAttacks[comboCounter].attackDirection.y,
           player.attackDetails.swordHeavyGroundAttacks[comboCounter].attackDirection.z,
           player.attackDetails.swordHeavyGroundAttacks[comboCounter].attackSpeed);

        //sets how long the movement lasts
        player.ActionMovement(player.attackDetails.swordHeavyGroundAttacks[comboCounter].attackSpeed);
    }

    public void StopMovement() {
        player.SetZeroVelocity();
    }
    #endregion
}
