using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class PlayerDeathState : PlayerState
{
    public PlayerDeathState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
    }

    public override void Enter()
    {
        base.Enter();

        //GameObject.Find("UI").GetComponent<UI>().SwitchOnEndScreen();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        //player.SetZeroVelocity();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        //we are dead, reduce the death timer
        player.RespawnTimer -= Del;

        if (player.RespawnTimer <= 0)
        {
            RespawnPlayer();

            player.StateMachine.ChangeState(player.IdleState);
        }
    }

    public void RespawnPlayer()
    {
        //respawn the player in our last respawn point
        Vector3 Pos = Vector3.zero;
        if (player.LastRespawn)
            Pos = player.LastRespawn.transform.position;
        //reset our position
        player.transform.position = Pos;
        //turn off kinematic body
        player.Rigid.isKinematic = false;
        //set on ground again
        player.StateMachine.ChangeState(player.IdleState);
    }
}
