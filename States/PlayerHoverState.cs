using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerHoverState : PlayerState
{
    CapsuleCollider col;

    public PlayerHoverState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        // Set up the references.
        
        col = player.GetComponent<CapsuleCollider>();
        player.Rigid.useGravity = false;
        //handle our fov
        //player.Cam.SetFOV(120);
    }

    public override void Exit()
    {
        base.Exit();
        //player.leapTowardsWall = true;
        player.Rigid.useGravity = true;
    }

    public override void Update()
    {
        base.Update();
        // Toggle fly by input, only if there is no overriding state or temporary transitions.
        if (Input.GetButtonUp("Fly"))
        {
            //player.Cam.ResetTargetOffsets();
            stateMachine.ChangeState(player.AirState);
        }

        
        // Set fly related variables on the Animator Controller.
        player.Anim.SetBool(player.flyBool, player.fly);
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        // Set camera limit angle related to fly mode.
        //player.Cam.SetMaxVerticalAngle(player.flyMaxVerticalAngle);

        FlyManagement(xInput, yInput);
    }

    // Deal with the player movement when flying.
    void FlyManagement(float horizontal, float vertical)
    {
        Vector3 forward = player.Cam.mainCamera.transform.TransformDirection(Vector3.forward);
        // Camera forward Y component is relevant when flying.
        forward = forward.normalized;

        Vector3 right = new Vector3(forward.z, 0, -forward.x);
        // Calculate target direction based on camera forward and direction key.
        Vector3 direction = forward * vertical + right * (horizontal * 2);

        // Apply movement directly to velocity for smoother control
        player.Rigid.velocity = direction * player.hoverSpeed;

        // Rotate the player to face the direction of movement
        if (direction.magnitude >= 0.1f) // Adjust threshold for rotation
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            player.Rigid.rotation = Quaternion.Slerp(player.Rigid.rotation, targetRotation, Time.deltaTime * player.TurnSpeed);
        }
    }
}
