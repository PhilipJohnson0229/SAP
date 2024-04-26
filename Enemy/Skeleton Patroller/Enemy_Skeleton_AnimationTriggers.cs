using UnityEngine;

public class Enemy_Skeleton_AnimationTriggers : MonoBehaviour
{
    //This is shorthand to grab the component
    [SerializeField]
    private Enemy_Skeleton enemy => GetComponentInParent<Enemy_Skeleton>();

    public void AnimationTrigger()
    {
        enemy.AnimationTrigger();
    }

    private void AttackTrigger()
    {
        //We will capture all colliders in one frame that are within the sphere
        Collider[] colliders = Physics.OverlapSphere(enemy.attackCheck.position, enemy.attackCheckRadius);

        foreach (var hit in colliders)
        {
            if ((hit.GetComponent<Player>() != null))
            {
                PlayerStats _target = hit.GetComponent<PlayerStats>();

                if (_target != null)
                {
                    enemy.stats.DoDamage(_target);
                }
            }
        }
    }

    private void SpeicalAttackTrigger()
    {
        //enemy.AnimationSpecialAttackTrigger();
    }

    private void OpenCounterWindow() => enemy.OpenCounterAttackWindow();
    private void CloseCounterWindow() => enemy.CloseCounterAttackWindow();
}

