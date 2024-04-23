using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerState
{
    protected PlayerStateMachine stateMachine;
    protected Player player;
    protected float xInput;
    protected float yInput;
    protected float Del;
    protected float InputMagnitude;
    protected Vector3 MoveDir;

    protected Rigidbody rb;

    private string animBoolName;
    protected float stateTimer;
    protected bool triggerCalled;

    public PlayerState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName)
    {
        this.player = _player;
        this.stateMachine = _playerStateMachine;
        this.animBoolName = _animBoolName;
    }

    public virtual void Enter()
    {
        //This is where we play the animation of the entered state
        /* player.GetAnim().SetBool(animBoolName, true);
         rb = player.GetRB();
         triggerCalled = false;*/
        rb = player.Rigid;
    }

    public virtual void Update()
    {
        stateTimer -= Time.deltaTime;

        xInput = Input.GetAxisRaw("Horizontal");
        yInput = Input.GetAxisRaw("Vertical");

        MoveDir = (player.Cam.transform.forward * yInput) + (player.Cam.transform.right * xInput);
        //player.GetAnim().SetFloat("yVelocity", rb.velocity.y);

        //player.AnimCtrl();
    }

    public virtual void FixedUpdate()
    {
        float horInput = Input.GetAxis("Horizontal");
        float verInput = Input.GetAxis("Vertical");

        Del = Time.deltaTime;
        InputMagnitude = new Vector2(horInput, verInput).normalized.magnitude;
        //movement direction
        Vector3 MoveDir = (player.Cam.transform.forward * verInput) + (player.Cam.transform.right * horInput);
        MoveDir.y = 0;
        //Debug.Log(InputMagnitude);
    }
    
    public virtual void Exit()
    {
        //When exit is called we set the condition to end the animation
        //player.GetAnim().SetBool(animBoolName, false);
    }

    public virtual void AnimationFinishTrigger()
    {
        Debug.Log("Trying to turn off the triggers");
        triggerCalled = true;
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
}
