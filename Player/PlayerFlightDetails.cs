using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Flight Data", menuName = "Data/Flight Details")]
public class PlayerFlightDetails : ScriptableObject
{
    [Header("Hovering")]
    public float hoverSpeed = 4.0f; // Default flying speed.
    public float sprintFactor = 2.0f; // How much sprinting affects fly speed.
    public float hoverMaxVerticalAngle = 60f; // Angle to clamp camera vertical movement when flying.

    [Header("Flying")]
    public float FlyingDirectionSpeed = 2f; //how much influence our direction relative to the camera will influence our flying
    public float FlyingRotationSpeed = 6f; //how fast we turn in air overall
    public float FlyingUpDownSpeed = 0.1f; //how fast we rotate up and down
    public float FlyingLeftRightSpeed = 0.1f;  //how fast we rotate left and right
    public float FlyingRollSpeed = 0.1f; //how fast we roll
    public float FlyingAcceleration = 4f; //how much we accelerate to max speed
    public float FlyingDecelleration = 1f; //how quickly we slow down when flying
    public float FlyingSpeed; //our max flying speed
    public float FlyingMinSpeed; //our flying slow down speed
    public float FlyingAdjustmentSpeed; //how quickly our velocity adjusts to the flying speed
    public float FlyingAdjustmentLerp = 0; //the lerp for our adjustment amount
    public int hoverBool; // Animator variable related to flying.
    public bool hover = false;

    public Vector3 movepos, targetDir, DownwardDirection; //where to move to
    public float ActGravAmt; //the actual gravity that is applied to our character
    public float ActionAirTimer; //the air timer counting our current actions performed in air
    public float FlownAdjustmentLerp = 1; //if we have flown this will be reset at 0, and effect turn speed on the ground

    [Header("Flying Physics")]
    public float FlyingGravityAmt = 2f; //how much gravity will pull us down when flying
    public float GlideGravityAmt = 4f; //how much gravity affects us when just gliding
    public float FlyingGravBuildSpeed = 3f; //how much our gravity is lerped when stopping flying
    public float FlyingVelocityGain = 2f; //how much velocity we gain for flying downwards
    public float FlyingVelocityLoss = 1f; //how much velocity we lose for flying upwards
    public float FlyingLowerLimit = -6f; //how much we fly down before a boost
    public float FlyingUpperLimit = 4f; //how much we fly up before a boost;
    public float GlideTime = 10f; //how long we glide for when not flying before we start to fall
    public bool isFreeFalling;
    public bool injuryProne;
    public bool soar = false;

    [Header("Wall Impact")]
    public float SpeedLimitBeforeCrash; //how fast we have to be going to crash
    public float StunPushBack;  //how much we are pushed back
    public float StunnedTime; //how long we are stunned for
    public float StunTimer; //the in use stun timer

}
