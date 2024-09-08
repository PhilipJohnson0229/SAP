using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFreeFallingState : PlayerAirState
{
    // Gravity multiplier for free falling
    public float freeFallGravityMultiplier = 300f;

    public PlayerFreeFallingState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.windEffet.Play();
        player.flightDetials.isFreeFalling = true;
    }

    public override void Exit()
    {
        base.Exit();
        player.windEffet.Stop();
        player.flightDetials.isFreeFalling = false;
    }

    public override void Update()
    {
        base.Update();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        if(player.transform.position.y > thresholdHeight)
        {
            player.Rigid.AddForce(Vector3.down * player.gravity.gravityScale * freeFallGravityMultiplier);
        }
        else
        {
            player.Rigid.AddForce(Vector3.down * player.gravity.gravityScale);
        }
        
    }

  
}
