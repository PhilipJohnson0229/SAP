using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRootmotionController : MonoBehaviour
{
    private Player player => GetComponentInParent<Player>();
    void OnAnimatorMove()
    {
        player.transform.position += player.Anim.deltaPosition;
        player.transform.forward = player.Anim.deltaRotation * transform.forward;
    }

    private void Update()
    {
        
    }



}
