using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissionObjective : MonoBehaviour
{
    public string missionId;

    public bool 
        killEnemy = false, 
        findItem = false, 
        reachLocation = false;

    public Enemy enemy;
    public ItemData item;
    public Vector3 location;
    public string sceneName;

    private void Start()
    {
        if(killEnemy)
        {
            enemy = GetComponent<Enemy>(); 
        }
    }

    private void Update()
    {
        if(enemy != null && enemy.Stats.isDead) {
            CompleteMission();
        }
    }

    public void CompleteMission()
    {
        MissionManager.instance.GetMission(missionId).MarkCompleted();
    }
}
