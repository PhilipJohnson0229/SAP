using System.Text;
using UnityEngine;


[CreateAssetMenu(fileName = "New Attack Data", menuName = "Data/Attack Details")]
public class PlayerAttackDetails : ScriptableObject
{
    [Header("Attack details")]
    public int attackLevel;

    public Vector3[] primaryAttackMovements;
    public Vector3[] primaryAirAttackMovement;
    public Vector3 defaultWeaponArtMovement;
    public Vector3 lightFallingAttackMovement;
    public Vector3 heavyFallingAttackMovement;

    public float[] primaryAttackSpeeds;
    public float[] primaryAirAttackSpeeds;
    public float[] primaryAttackTimes;

    public Vector3[] heavyAttackMovements;
    public float[] heavyAttackSpeeds;
    public float[] heavyAttackTimes;

    public float[] heavyAirAttackSpeeds;
    public float[] heavyAirAttackTimes;

    public float lightFallingAttackSpeed;
    public float lightFallingAirAttackSpeed;
    public float lightAirAttackTime;

    public float heavyFallingAttackSpeed;
    public float heavyFallingAirAttackSpeed;
    public float heavyFallingAttackTime;

    public float counterAttackDuration = .2f;
    public float weaponArtCooldown = 2f;
    public float heavyAttackCooldown = 0.5f;
    public int primaryAttackComboCeiling;
    public int heavyAttackComboCeiling;
    protected StringBuilder sb = new StringBuilder();


}
