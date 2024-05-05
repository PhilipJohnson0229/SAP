using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReturnFromCutsceneCamController : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Camera.main != null)
        {
            if (Camera.main.transform.position == transform.position)
            {
                this.gameObject.SetActive(false);
            }
        }
    }
}