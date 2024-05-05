using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class MissionManager : MonoBehaviour, ISaveManager
{
    public static MissionManager instance;
    public List<Mission> missions = new List<Mission>();

    private void Awake()
    {
        if (instance != null)
            Destroy(instance.gameObject);
        else
            instance = this;
    }

    public Mission GetMission(string id) {
        //lambda expression
        Mission mission = missions.FirstOrDefault(m => m.missionId == id);
        return mission;
    }

    public void LoadData(GameData _data)
    {
        return;
    }

    public void SaveData(GameData _data)
    {
        return;
    }
}
