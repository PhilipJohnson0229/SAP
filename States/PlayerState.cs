using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerState
{
    protected PlayerStateMachine stateMachine;
    protected Player player;
    protected float xInput;
    protected float yInput;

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
    }

    public virtual void Update()
    {
        stateTimer -= Time.deltaTime;

        xInput = Input.GetAxisRaw("Horizontal");
        yInput = Input.GetAxisRaw("Vertical");
        //player.GetAnim().SetFloat("yVelocity", rb.velocity.y);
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
}
