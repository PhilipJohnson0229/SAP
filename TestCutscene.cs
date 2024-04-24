using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestCutscene : MonoBehaviour
{
    public GameObject cutscene;
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player") { 
            cutscene.SetActive(true);
        }
    }
}
