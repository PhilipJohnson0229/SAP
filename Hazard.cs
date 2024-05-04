using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hazard : MonoBehaviour
{
    private void OnTriggerEnter(Collider collision)
    {
        //check if player
        /*Player Ply = collision.gameObject.GetComponent<Player>();
        if (!Ply)
            return;*/

        //Ply.Damage();
    }
}
