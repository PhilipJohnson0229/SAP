using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWeaponArtState : PlayerState
{
    public int comboCounter { get; private set; }

    public PlayerWeaponArtState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        AudioManager.instance.PlaySFX(2, null); // attack sound effect

        player.SetZeroVelocity();

        if (player.Cam.enemy != null)
        {
            float distance = Vector3.Distance(player.transform.position, player.Cam.enemy.position);
            if (distance < 3.5f)
            {
                RotateToEnemy();
            }
        }

        comboCounter = 0;
        player.attackDetails.attackLevel = 3;

        player.Anim.SetInteger("ComboCounter", comboCounter);
        player.Anim.SetInteger("AttackLevel", player.attackDetails.attackLevel);

        player.SetAttackVelocity(
            player.attackDetails.defaultWeaponArtMovement.x,
            player.attackDetails.defaultWeaponArtMovement.y,
            player.attackDetails.defaultWeaponArtMovement.z,
            2f);

        player.attackDetails.weaponArtCooldown = .5f;
        stateTimer = .1f;

        /*player.Anim.applyRootMotion = true;
        player.rmController.enabled = true;*/
    }


    public override void Exit()
    {
        base.Exit();
        player.attackDetails.attackLevel = 0;

       /* player.Anim.applyRootMotion = false;
        player.rmController.enabled = false;*/
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer < 0)
        {
            //player.SetZeroVelocity();
        }

        if (triggerCalled)
        {
            stateMachine.ChangeState(player.IdleState);
        }
    }
}
