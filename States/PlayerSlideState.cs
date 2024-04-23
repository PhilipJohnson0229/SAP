using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerSlideState : PlayerState
{
    public PlayerSlideState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit() 
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        //if we press jump
        if (Input.GetButtonDown("Jump"))
        {
            //leap
            player.Anim.SetTrigger("Leap");
            stateMachine.ChangeState(player.LeapForwardState);

            //create jumpfx
            player.Visual.JumpHeavy();

            return;
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        //Reduce Sliding Timer
        player.SlidingTimer += Del;

        float Mag = new Vector2(player.Rigid.velocity.x, player.Rigid.velocity.z).magnitude;
        float Control = 1;

        if (player.SlidingTimer > player.SlideTime)
        {
            //slow our slide now
            Control = 0.5f;
            //go back to grounded if we have finished a slide
            if (Mag <= player.SlideSpeedLimit)
                player.StateMachine.ChangeState(player.IdleState);
        }

        //move ourself
        SlidePlayer(Mag, Control, Del, player.DirectionControl);
        player.TurnPlayer(MoveDir, Del, player.TurnSpeedSliding, Vector3.up);
        //reduce our speed to a crouch
        player.LerpSpeed(1, Del, player.CrouchSpeed, 0);

        //check for the ground 
        Vector3 Grounded = player.Coli.CheckFloor(-Vector3.up);

        //we are in the air
        if (Grounded == Vector3.zero)
        {
            if (player.InAirTimer > 0.05f)
            {
                player.StateMachine.ChangeState(player.AirState);
                return;
            }
            else
            {
                player.InAirTimer += Del;
            }
        }
        else
            player.InAirTimer = 0;
    }

    public void SlidePlayer(float Spd, float Magnitude, float D, float Ctrl)
    {
        //move ourself forawrds
        Vector3 MovementDirection = player.transform.forward;
        //apply speed
        MovementDirection = MovementDirection * Spd * Magnitude;
        //apply Gravity and Y velocity to the movement direction 
        MovementDirection.y = player.Rigid.velocity.y;
        //lerp to our movement direction based on how much airal control we have
        Vector3 LerpVelocity = Vector3.Lerp(player.Rigid.velocity, MovementDirection, Ctrl * D);
        //stick to grounds
        LerpVelocity += -player.transform.up * player.Stickyness;
        //add rigidbody
        player.Rigid.velocity = LerpVelocity;
    }
}
