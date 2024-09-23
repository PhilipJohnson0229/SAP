using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

[System.Serializable]
public class PlayerState
{
    protected PlayerStateMachine stateMachine;
    protected Player player;
    protected float xInput;
    protected float yInput;
    protected float Del;
    protected float InputMagnitude;
    protected float timeSinceLastDash;
    protected Vector3 MoveDir;
    protected Vector3 Grounded;

    protected Rigidbody rb;

    private string animBoolName;
    protected float stateTimer;
    protected bool triggerCalled;
    protected string hoverButton = "Fly";
    protected AnimatorStateInfo stateInfo;
    protected AnimatorClipInfo[] clipInfo;// Default fly button.

    //Constructor
    public PlayerState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName)
    {
        this.player = _player;
        this.stateMachine = _playerStateMachine;
        this.animBoolName = _animBoolName;
    }

    public virtual void Enter()
    {
        //This is where we play the animation of the entered state
        player.Anim.SetBool(animBoolName, true);
        triggerCalled = false;
        rb = player.Rigid;
    }

    public virtual void Update()
    {
        stateTimer -= Time.deltaTime;

        xInput = Input.GetAxis("Horizontal");
        yInput = Input.GetAxis("Vertical");

        MoveDir = (player.Cam.transform.forward * yInput) + (player.Cam.transform.right * xInput);

        if (player.dashed)
        {
            player.dashUsageTimer -= Time.deltaTime;
            if(player.dashUsageTimer < 0 )
            {
                player.dashUsageTimer = 0;
                player.dashed = false;
            }
        }
        InputMagnitude = new Vector3(xInput, yInput, 0).normalized.magnitude;
        //player.debugTest.text = "Input Magnitude: " + InputMagnitude;
        clipInfo = player.Anim.GetCurrentAnimatorClipInfo(0); // Layer 0 by default
        stateInfo = player.Anim.GetCurrentAnimatorStateInfo(0);
    }

    public virtual void FixedUpdate()
    {
       /* float horInput = Input.GetAxis("Horizontal");
        float verInput = Input.GetAxis("Vertical");*/

        Del = Time.deltaTime;
        
    }
    
    public virtual void Exit()
    {
        //When exit is called we set the condition to end the animation
        player.Anim.SetBool(animBoolName, false);
    }

    public virtual void AnimationFinishTrigger()
    {
        triggerCalled = true;
    }

    public virtual void ActionMovement(float time) {
        stateTimer = time;
    }

    public float GetStateTimer()
    {
        return stateTimer;
    }

    public float GetXInput()
    {
        return xInput;
    }

    public void SetXInput(float value)
    {
        xInput = value;
    }

    // Set the last player direction of facing.
    public void SetLastDirection(Vector3 direction)
    {
        player.lastDirection = direction;
    }

    public void TurnPlayer(Vector3 Dir, float D, float turn, Vector3 FloorDirection)
    {
        //old rotation settings
        float singleStep = (turn * Time.deltaTime);

        //lerp our upwards rotation to stick to the floor
        Vector3 LerpDir = Vector3.Lerp(player.transform.up, FloorDirection, D * 8f);
        player.transform.rotation = Quaternion.FromToRotation(player.transform.up, LerpDir) * player.transform.rotation;

        //lerp our transform rotation to the direction of movement input
        if (Dir == Vector3.zero)
            Dir = player.transform.forward;
        Quaternion SlerpRot = Quaternion.LookRotation(Dir, player.transform.up);
        player.transform.rotation = Quaternion.Slerp(player.transform.rotation, SlerpRot, turn * D);
    }

    // Put the player on a standing up position based on last direction faced.
    public void Repositioning()
    {
        if (player.lastDirection != Vector3.zero)
        {
            player.lastDirection.y = 0;
            Quaternion targetRotation = Quaternion.LookRotation(player.lastDirection);
            Quaternion newRotation = Quaternion.Slerp(player.Rigid.rotation, targetRotation, 0.06f);
            player.Rigid.MoveRotation(newRotation);
        }
    }

    public void RotateToEnemy()
    {
        if (!player.Cam.enemy)
        {
            return;
        }
        // Get the direction to the enemy
        Vector3 directionToEnemy = (player.Cam.enemy.position - player.transform.position).normalized;

        // Ignore the Y component to avoid tilting the player up or down
        if(!player.flightDetials.hover)
        {
            directionToEnemy.y = 0f;
        }        

        // Rotate the player to face the enemy
        Quaternion targetRotation = Quaternion.LookRotation(directionToEnemy);
        player.transform.rotation = Quaternion.Slerp(player.transform.rotation, targetRotation, 100);
    }
    public void RampDownSpeed(float speed)
    {
        speed -= Time.deltaTime * .5f;

        if (speed >= 0)
        {
            player.Rigid.AddForce(player.transform.forward * speed, ForceMode.Acceleration);
        }
    }

}
