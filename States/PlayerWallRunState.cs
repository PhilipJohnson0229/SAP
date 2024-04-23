using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static Player;

public class PlayerWallRunState : PlayerState
{
    public PlayerWallRunState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.Cam.SetFOV(100);

        player.OnGroundTimer = 0; //remove the on ground timer
        player.InAirTimer = 0; //remove the in air timer
        player.CurrentState = PlayerStates.OnWalls;

        if (player.leapTowardsWall)
        {
            player.leapTowardsWall = false;
            player.ActSpeed *= 2.5f;
        }
       
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (player.Rigid.velocity.y < 6)
        {
            if (xInput != 0 || yInput != 0)
            {
                Vector3 LedgePos = player.Coli.CheckLedges(-player.transform.up, Vector3.up);

                if (LedgePos != Vector3.zero)
                {
                    player.LedgeGrab(LedgePos);
                }
            }
        }

        //if we press jump
        if (Input.GetButtonDown("Jump"))
        {
            //normal jump
            stateMachine.ChangeState(player.WallJumpState);
            //player.JumpUp(player.JumpHeight, -10);

            return;
        }

        //Check if there is a wall to run on
        Vector3 Wall = player.CheckWalls(-player.WallNormal);

        //we are no longer on the wall, fall off it
        if (Wall == Vector3.zero)
        {
            Wall = player.CheckWalls(MoveDir);
            stateMachine.ChangeState(player.AirState);
            return;
        }

        //check for the ground 
        Vector3 Grounded = player.Coli.CheckFloor(-Vector3.up);

        //we are on the ground
        if (Grounded != Vector3.zero)
        {
            stateMachine.ChangeState(player.IdleState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        //tick our wall run timer
        player.ActWallRunTime += Del;

        //move our player when on a wall
        WallMove(MoveDir, InputMagnitude, Del);

        Vector3 WallDir = player.WallNormal;
        //turn our player with the on walls modifier
        player.TurnPlayer(MoveDir, Del, player.TurnSpeedOnWalls, WallDir);
    }

    public void WallMove(Vector3 MovDir, float InputDir, float D)
    {
        //get the direction to run up this wall if we press forward (keep in mind this only works if the wall is infront or to the side of the player as we run along on, on walls to our immediate right or left we slide down
        Vector3 MovementDirection = Vector3.up;
        MovementDirection = MovementDirection * player.WallRunUpwardsMovement;

        //our x z velocity are our momentum applied to our forward direction
        MovementDirection += player.transform.forward * player.ActSpeed;
        MovementDirection += -player.WallNormal * 2f; //push down onto wall

        Vector3 LerpVelocity = Vector3.Lerp(player.Rigid.velocity, MovementDirection, player.WallRunSpeedAcceleration * D);
        player.Rigid.velocity = LerpVelocity;
    }
}
