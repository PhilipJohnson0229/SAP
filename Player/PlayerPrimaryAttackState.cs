using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPrimaryAttackState : PlayerState
{
    public int comboCounter { get; private set; }
    private float comboWindow = .5f;
    private float lastTimeAttacked;

    public PlayerPrimaryAttackState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        //AudioManager.instance.PlaySFX(2, null); // attack sound effect

        player.Rigid.velocity = Vector3.zero;
        
        if (player.Cam.enemy != null)
        {
            float distance = Vector3.Distance(player.transform.position, player.Cam.enemy.position);
            if (distance < 3.5f)
            {
                RotateToEnemy();
            }
        }
       
        
        if (comboCounter > 2 || Time.time >= lastTimeAttacked + comboWindow)
            comboCounter = 0;

        player.Anim.SetInteger("ComboCounter", comboCounter);


        player.SetVelocity(
            player.attackMovement[comboCounter].x , 
            player.attackMovement[comboCounter].y, 
            player.attackMovement[comboCounter].z, 
            player.attackSpeeds[comboCounter]);

        stateTimer = .1f;
    }


    public override void Exit()
    {
        base.Exit();
        //player.StartCoroutine("BusyFor", .15f);
        comboCounter++;
        lastTimeAttacked = Time.time;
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

    private void RotateToEnemy()
    {
        if (!player.Cam.enemy){
            return;
        }
        // Get the direction to the enemy
        Vector3 directionToEnemy = (player.Cam.enemy.position - player.transform.position).normalized;

        // Ignore the Y component to avoid tilting the player up or down
        directionToEnemy.y = 0f;

        // Rotate the player to face the enemy
        Quaternion targetRotation = Quaternion.LookRotation(directionToEnemy);
        player.transform.rotation = Quaternion.Slerp(player.transform.rotation, targetRotation, 100);
        Debug.Log(directionToEnemy);
    }
}
