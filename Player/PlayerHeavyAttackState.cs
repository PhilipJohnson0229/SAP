using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHeavyAttackState : PlayerState
{
    public int comboCounter { get; private set; }
    public int HeavyComboCounter { get; private set; }
    private float comboWindow = .5f;
    private float lastTimeAttacked;
    private bool chargingAttackReleased;
    private float chargeTimer;
    private float maxChargeTime = 1f; // Maximum time for charging in seconds

    public PlayerHeavyAttackState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        AudioManager.instance.PlaySFX(2, null); // attack sound effect

        if (player.Cam.enemy != null)
        {
            float distance = Vector3.Distance(player.transform.position, player.Cam.enemy.position);
            if (distance < 3.5f)
            {
                RotateToEnemy();
            }
        }

        comboCounter = 0;

        if (HeavyComboCounter > 1 || Time.time >= lastTimeAttacked + comboWindow)
            HeavyComboCounter = 0;
        player.attackLevel = 2;

        player.Anim.SetInteger("ComboCounter", comboCounter);
        player.Anim.SetInteger("HeavyComboCounter", HeavyComboCounter);
        player.Anim.SetInteger("AttackLevel", player.attackLevel);
        
        player.SetZeroVelocity();

        player.SetAttackVelocity(
            player.defaultHeavyAttackMovement.x,
            player.defaultHeavyAttackMovement.y,
            player.defaultHeavyAttackMovement.z,
            2f);

        stateTimer = .4f;
        player.isCharging = false;
        chargeTimer = 0f;

        player.heavyAttackCooldown = 0.2f;

        /*player.Anim.applyRootMotion = true;
        player.rmController.enabled = true;*/
    }


    public override void Exit()
    {
        base.Exit();
        player.isCharging = false;
        //chargingAttackReleased = false;
        player.chargeAttackReleased = false;
        HeavyComboCounter++;
        lastTimeAttacked = Time.time;
        /*player.Anim.applyRootMotion = false;
        player.rmController.enabled = false;*/
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer < 0)
        {
            player.SetZeroVelocity();
        }

        if (triggerCalled)
        {
            stateMachine.ChangeState(player.IdleState);
        }

        // Check if heavy attack button is pressed
        if (Input.GetKey(KeyCode.O) && !chargingAttackReleased)
        {
            // Start charging if not already charging
            if (!player.isCharging)
            {
                player.isCharging = true;
                chargeTimer = 0f;
            }

            // Increase charge timer
            chargeTimer += Time.deltaTime;

            // Cap charge timer to max charge time
            chargeTimer = Mathf.Clamp(chargeTimer, 0f, maxChargeTime);

            // Update animation speed based on charge progress
            float chargePercent = chargeTimer / maxChargeTime;
            player.Anim.SetFloat("AttackCharge", chargePercent);

            float animationSpeed = CalculateAnimationSpeed(chargePercent);
            player.Anim.SetFloat("ChargedAttackSpeed", animationSpeed); 
            // Assuming you have a parameter "HeavyAttackSpeed" in your animator controller

            if(chargePercent < 0.5)
            {
                player.Anim.speed = animationSpeed;
            }
            else
            {
                player.Anim.speed = 1f;
            }

        }
        else
        {
            player.isCharging = false;
            player.chargeAttackReleased = true;
            chargeTimer = 0f;
            player.Anim.speed = 1f;
            player.Anim.SetFloat("AttackCharge", 1);
        }
    }

    private void PerformHeavyAttack(float chargeTime)
    {
        // Adjust attack power based on charge time
        float attackPower = CalculateAttackPower(chargeTime);

        // Apply attack power to the heavy attack
        //we'll have to add a method like this to the stats to adjust the attack power
        //player.SetHeavyAttackPower(attackPower);
        // Set animation speed based on charge time
        float animationSpeed = CalculateAnimationSpeed(chargeTime);
        player.Anim.SetFloat("HeavyAttackSpeed", animationSpeed); // Assuming you have a parameter "HeavyAttackSpeed" in your animator controller


        // Play heavy attack animation
        //player.Anim.SetTrigger("ReleaseChargedAttack");

        // Play heavy attack sound effect
        //AudioManager.instance.PlaySFX(2, null); // attack sound effect

        // Apply any other effects or modifications based on charge time
        // For example, increase attack range, add visual effects, etc.
    }

    private float CalculateAttackPower(float chargeTime)
    {
        
        // Example calculation: Attack power increases linearly with charge time
        // Adjust this calculation based on your game's design and balance
        float maxAttackPower = 100f; // Maximum attack power
        return Mathf.Lerp(0f, maxAttackPower, chargeTime / maxChargeTime);
    }

    private float CalculateAnimationSpeed(float chargeTime)
    {
        // Example calculation: Animation speed increases with charge time
        // Adjust this calculation based on your game's design and balance
        float maxAnimationSpeed = .1f; // Maximum animation speed
        return Mathf.Lerp(1f, maxAnimationSpeed, chargeTime / maxChargeTime);
    }

    void OnAnimatorMove()
    {
        Vector3 newPosition = player.transform.position;
        newPosition.z += player.Anim.GetFloat("Runspeed") * Time.deltaTime;
        player.transform.position = newPosition;
    }
}
