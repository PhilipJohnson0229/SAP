using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : CharacterStats
{
    private Player player;
    public PlayerState damageState;
    public UICtrl Controller;
    protected override void Start()
    {
        base.Start();

        player = GetComponent<Player>();
    }

    public override void TakeDamage(int _damage)
    {
        base.TakeDamage(_damage);

        //this is ok for now but we need a separate AirDamageState for air combat
        //we can use player.hover to check for flight
        player.StateMachine.ChangeState(damageState);
    }

    protected override void Die()
    {
        base.Die();
        //player.Die();

        GameManager.instance.lostCurrencyAmount = PlayerManager.instance.currency;
        PlayerManager.instance.currency = 0;

        GetComponent<PlayerItemDrop>()?.GenerateDrop();
    }

    protected override void DecreaseHealthBy(int _damage)
    {
        base.DecreaseHealthBy(_damage);

        if (isDead)
            return;

        if (_damage > GetMaxHealthValue() * .3f)
        {
           // player.SetupKnockbackPower(new Vector2(10, 6));
            //player.fx.ScreenShake(player.fx.shakeHighDamage);


            int randomSound = Random.Range(34, 35);
            AudioManager.instance.PlaySFX(randomSound, null);

        }

        ItemData_Equipment currentArmor = Inventory.instance.GetEquipment(EquipmentType.Armour);

        if (currentArmor != null)
            currentArmor.Effect(player.transform);
    }

    public void CloneDoDamage(CharacterStats _targetStats, float _multiplier)
    {
        if (TargetCanAvoidAttack(_targetStats))
            return;

        int totalDamage = damage.GetValue() + strength.GetValue();

        if (_multiplier > 0)
            totalDamage = Mathf.RoundToInt(totalDamage * _multiplier);

        if (CanCrit())
        {
            totalDamage = CalculateCriticalDamage(totalDamage);
        }

        totalDamage = CheckTargetArmor(_targetStats, totalDamage);
        _targetStats.TakeDamage(totalDamage);

        DoMagicalDamage(_targetStats); // remove if you don't want to apply magic hit on primary attack
    }

    public void TickVelocity()
    {
       float Acel = player.Rigid.velocity.magnitude;
       //Controller.SetAcceleration(Mathf.RoundToInt(Acel));
    }
}
