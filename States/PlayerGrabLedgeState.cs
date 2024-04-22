using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerGrabLedgeState : PlayerState
{
    public PlayerGrabLedgeState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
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
        player.Rigid.velocity = Vector3.zero;
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        player.TurnPlayer(player.transform.forward, Del, player.TurnSpeed, Vector3.up);

        //tick ledge grab time 
        player.ActPullTm += Del;

        //pull up the ledge
        float PullUpLerp = player.ActPullTm / player.PullUpTime;

        if (PullUpLerp < 0.5)
        {
            //lerp our player upwards to the leges y position
            float LAmt = PullUpLerp * 2;
            player.transform.position = Vector3.Lerp(player.OrigPos, new Vector3(player.OrigPos.x, player.LedgePos.y, player.OrigPos.z), LAmt);
        }
        else if (PullUpLerp <= 1)
        {
            //set new pull up position
            if (player.OrigPos.y != player.LedgePos.y)
                player.OrigPos = new Vector3(player.transform.position.x, player.LedgePos.y, player.transform.position.z);


            //move to the ledge position
            float LAmt = (PullUpLerp - 0.5f) * 2;
            player.transform.position = Vector3.Lerp(player.OrigPos, player.LedgePos, PullUpLerp);
        }
        else
        {
            //we have finished pulling up!
            stateMachine.ChangeState(player.IdleState);
        }
    }
}


