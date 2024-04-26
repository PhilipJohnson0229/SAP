using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerDashState : PlayerState
{
    public PlayerDashState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.Rigid.velocity = Vector3.zero;
        //player.skill.dash.CloneOnDash();
        stateTimer = player.dashDuration;
        player.dashUsageTimer = player.dashCooldown;
        timeSinceLastDash = 0;
        player.Stats.MakeInvincible(true);
       
    }

    public override void Exit()
    {
        base.Exit();
        timeSinceLastDash = Time.time;
        player.Stats.MakeInvincible(false);
        player.dashed = true;
    }

    public override void Update()
    {
        base.Update();
        //Debug.Log("Dash State" + stateTimer);
        if (player.Coli.CheckFloor(-Vector3.up) != Vector3.zero && 
            player.Coli.CheckWall(MoveDir) != Vector3.zero)
        {
            stateMachine.ChangeState(player.WallRunState);
        }

        //player.SetVelocity(MoveDir.x, MoveDir.y, MoveDir.z, player.dashSpeed);

        if (stateTimer < 0) 
        {
            stateMachine.ChangeState(player.IdleState);
        }

        //the after image controller you we just made
        player.aiController.SpawnAfterimage();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        // Apply velocity using AddForce
        if(stateTimer > 0)
        {
            player.Rigid.AddForce(player.transform.forward * player.dashSpeed, ForceMode.VelocityChange);
        }
        //player.SetVelocity(dashDirection.x, dashDirection.y, dashDirection.z, player.dashSpeed);
    }

    private Vector3 GetDashDirection()
    {

        // If there is directional input, dash in that direction
        if (InputMagnitude != 0)
        {
            Vector3 inputDirection = new Vector3(xInput, 0f, yInput).normalized;
            return inputDirection;
        }
        // If no input, dash in the forward vector
        else
        {
            return player.transform.forward;
        }
    }
}
