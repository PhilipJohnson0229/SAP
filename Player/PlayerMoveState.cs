using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveState : PlayerGroundedState
{
    public PlayerMoveState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        //AudioManager.instance.PlaySFX(14, null);
        player.Coli.Col.material.dynamicFriction = 0f;
    }

    public override void Exit()
    {
        base.Exit();
        //AudioManager.instance.StopSFX(14);
    }

    public override void Update()
    {
        base.Update();
        if (InputMagnitude == 0)
        {
            stateMachine.ChangeState(player.IdleState);
        }

        if (Input.GetKeyUp(KeyCode.I) && !player.isSprinting)
        {
            stateMachine.ChangeState(player.PrimaryAttackState);
        }

        if (Input.GetKeyUp(KeyCode.I) && player.isSprinting)
        {
            stateMachine.ChangeState(player.PlayerRunningPrimaryAttackState);
        }

        if (Input.GetKeyUp(KeyCode.O) && !player.isSprinting)
        {
            stateMachine.ChangeState(player.HeavyAttackState);
        }

        if (Input.GetKeyUp(KeyCode.O) && player.isSprinting)
        {
            stateMachine.ChangeState(player.PlayerRunningHeavyAttackState);
        }

        if (Input.GetKeyUp(KeyCode.P) && player.attackDetails.weaponArtCooldown <= 0)
        {
            stateMachine.ChangeState(player.WeaponArtState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        
        //find the direction to move in, based on the direction inputs
        Vector3 MovementDirection = MoveDir * InputMagnitude;
        MovementDirection = MovementDirection.normalized;
        //if we are no longer pressing and input, carryon moving in the last direction we were set to move in
        if (MoveDir == Vector3.zero)
            MovementDirection = player.transform.forward;

        MovementDirection = MovementDirection * player.ActSpeed;

        //apply Gravity and Y velocity to the movement direction 
        MovementDirection.y = player.Rigid.velocity.y;

        float AdjustCtrl = player.DirectionControl;
        //lerp to our movement direction based on how much airal control we have
        Vector3 LerpVelocity = Vector3.zero;

        //set velocity
        if (InputMagnitude > 0)
        {
            LerpVelocity = Vector3.Lerp(player.Rigid.velocity, MovementDirection, AdjustCtrl * Del);
            //stick to grounds
            LerpVelocity += -player.transform.up * player.Stickyness;
        }
        else
        {
            LerpVelocity = Vector3.zero;
        }

        player.Rigid.velocity = LerpVelocity;
    }   
}
