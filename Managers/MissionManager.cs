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
        foreach (KeyValuePair<string, bool> pair in _data.acceptedMissions)
        {
            foreach (Mission mission in missions)
            {
                if (mission != null && mission.missionId == pair.Key)
                {
                    mission.isAccepted = pair.Value;
                }
            }
        }

        foreach (KeyValuePair<string, bool> pair in _data.completedMissions)
        {
            foreach (Mission mission in missions)
            {
                if (mission != null && mission.missionId == pair.Key)
                {
                    mission.isCompleted = pair.Value;
                }
            }
        }

        foreach (KeyValuePair<string, bool> pair in _data.rewardedMissions)
        {
            foreach (Mission mission in missions)
            {
                if (mission != null && mission.missionId == pair.Key)
                {
                    mission.rewardGiven = pair.Value;
                }
            }
        }
    }

    public void SaveData(GameData _data)
    {
        _data.acceptedMissions.Clear();
        _data.completedMissions.Clear();
        _data.rewardedMissions.Clear();

        foreach (Mission item in missions)
        {
            _data.acceptedMissions.Add(item.missionId, item.isAccepted);
            _data.completedMissions.Add(item.missionId, item.isCompleted);
            _data.rewardedMissions.Add(item.missionId, item.rewardGiven);
        }
    }
}
