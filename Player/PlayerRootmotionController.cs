using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRootmotionController : MonoBehaviour
{
    private Player player => GetComponentInParent<Player>();
    AnimatorStateInfo _stateInfo;

    void OnAnimatorMove()
    {
        if(player.Anim.applyRootMotion)
        {
            player.transform.position += player.Anim.deltaPosition;
            player.transform.forward = player.Anim.deltaRotation * transform.forward;
        }
    }



}
