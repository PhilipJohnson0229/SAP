using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerBackflipState : PlayerState
{
    public PlayerBackflipState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        //rb.velocity = new Vector3(rb.velocity.x, player.jumpForce, 0);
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
        Vector3 ForceAmt = (player.transform.up * player.BackFlipHeight) + (player.transform.forward * (-player.BackFlipBackwards + AddAmt));
        player.Rigid.AddForce(ForceAmt, ForceMode.Impulse);
        //we are now in the air
        player.StateMachine.ChangeState(player.AirState);
    }
}
