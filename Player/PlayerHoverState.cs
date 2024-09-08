using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHoverState : PlayerFlyState
{
    CapsuleCollider col;

    public PlayerHoverState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        // Set up the references.
        //deal with the multiple camers
        player.flightDetials.soar = false;
        player.flightDetials.hover = true;
        player.Cam.transform.parent = null;
        player.Cam.gameObject.SetActive(true);
        player.CamFol.transform.parent = player.transform;
        player.CamFol.transform.localPosition = new Vector3(0, 0, 0);
        player.CamFol.transform.localRotation = Quaternion.identity;
        player.CamFol.gameObject.SetActive(false);

        col = player.GetComponent<CapsuleCollider>();
        //player.Rigid.useGravity = false;
        player.gravity.useGravity = false;
    }

    public override void Exit()
    {
        base.Exit();
        player.flightDetials.hover = false;
    }

    public override void Update()
    {
        base.Update();
        // Toggle fly by input, only if there is no overriding state or temporary transitions.
        player.Visual.WindAudioSetting(Del * 4, .2f);
        if (Input.GetButtonUp("Fly"))
        {
            stateMachine.ChangeState(player.AirState);
        }

        if(Input.GetKey(KeyCode.Space)) 
        {
            player.Coli.FloorDis = 0.25f;
            stateMachine.ChangeState(player.SoarState);
        }

        bool canAttack = player.Anim.GetCurrentAnimatorStateInfo(0).IsName("Hover");

        if (canAttack)
        {
            if (Input.GetKeyUp(KeyCode.I))
            {
                stateMachine.ChangeState(player.PrimaryAirAttackState);
            }

            if (Input.GetKeyUp(KeyCode.O))
            {
                stateMachine.ChangeState(player.AirHeavyAttackState);
            }

            if (Input.GetKeyUp(KeyCode.P) && player.attackDetails.weaponArtCooldown <= 0 &&
                player.StateMachine.currentState != player.AirWeaponArtState)
            {
                stateMachine.ChangeState(player.AirWeaponArtState);
            }
        }
        

        if (Input.GetKeyUp(KeyCode.H) && !player.dashed/*&& SkillManager.instance.dash.CanUseSkill()*/)
        {
            stateMachine.ChangeState(player.AirDashState);
        }

        // Set fly related variables on the Animator Controller.
        //player.Anim.SetBool(player.hoverBool, player.hover);

        if (player.attackDetails.weaponArtCooldown > 0)
        {
            player.attackDetails.weaponArtCooldown -= Time.deltaTime;
        }

        if (player.attackDetails.heavyAttackCooldown > 0)
        {
            player.attackDetails.weaponArtCooldown -= Time.deltaTime;
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        HoverManagement(xInput, yInput);
    }

    // Deal with the player movement when flying.
    void HoverManagement(float horizontal, float vertical)
    {
        Vector3 forward = player.Cam.mainCamera.transform.TransformDirection(Vector3.forward);
        // Camera forward Y component is relevant when flying.
        //forward = forward.normalized;

        Vector3 right = new Vector3(forward.z, 0, -forward.x);
        // Calculate target direction based on camera forward and direction key.
        Vector3 direction = forward * vertical + right * (horizontal * 2);

        float targetHoverSpeed;
        
        // Apply movement directly to velocity for smoother control
        if (Input.GetKey(KeyCode.LeftShift))
        {
           targetHoverSpeed = player.flightDetials.hoverSpeed * player.flightDetials.sprintFactor;
        }
        else
        {
            targetHoverSpeed = player.flightDetials.hoverSpeed;
        }

        player.Rigid.velocity = direction * targetHoverSpeed;

        if (Input.GetKey(KeyCode.Q))
        {

            player.Rigid.AddForce(player.transform.up * 500);
        }

        if (Input.GetKey(KeyCode.E))
        {

            player.Rigid.AddForce(-player.transform.up * 500);
        }

        // Rotate the player to face the direction of movement
        if (direction.magnitude >= 0.1f) // Adjust threshold for rotation
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            player.Rigid.rotation = Quaternion.Slerp(player.Rigid.rotation, targetRotation, Time.deltaTime * (player.TurnSpeed * 1.5f));
        }
    }
}
