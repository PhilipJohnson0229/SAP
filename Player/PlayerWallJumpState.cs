using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWallJumpState : PlayerState
{
    public PlayerWallJumpState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        //create jumpfx
        player.Visual.Jump();
        Debug.Log("Just wall jumped");

        Quaternion oppositeRotation = player.transform.rotation;
        oppositeRotation.x = 0;
        oppositeRotation.y *= -1;
        oppositeRotation.z = 0;
        player.transform.rotation = oppositeRotation;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        
        //reduce our velocity on the y axis so our jump force can be added
        Vector3 VelAmt = player.Rigid.velocity;
        //clamp velocity
        VelAmt.y = 0;
        float AddAmt = VelAmt.magnitude; //get speed to add to our jump
        AddAmt = Mathf.Clamp(AddAmt, -player.MaxSpeedBoostOnJump, player.MaxSpeedBoostOnJump);

        player.Rigid.velocity = Vector3.zero;
        //add our jump force
        Vector3 ForceAmt = (player.transform.up * player.JumpHeight) + (player.transform.forward * (5 + AddAmt));
        player.Rigid.AddForce(ForceAmt, ForceMode.Impulse);
        //we are now in the air
        player.StateMachine.ChangeState(player.AirState);
    }
}

