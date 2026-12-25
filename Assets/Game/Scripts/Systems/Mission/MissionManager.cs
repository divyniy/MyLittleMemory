using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MissionManager : MonoBehaviour, IService, IMissionManager
{
    [SerializeField] private Mission[] missionList;

    private Dictionary<string, Mission> currentMissions = new Dictionary<string, Mission>();
    private Mission currentMission;

    private void RegisterMissions()
    {
        foreach(Mission mission in missionList)
        {
            currentMissions.Add(mission.id, mission);
            mission.data.onCompleting.AddListener(ChangeCurrentMission); 
        }
    }

    public void AddPointById(string id)
    {
        currentMissions.TryGetValue(id, out Mission mission);
        mission.data.AddCount();
    }

    public void ChangeCurrentMission()
    {
        Debug.Log("Mission Changed");
        if(!currentMission.data.IsMissionCompleted) return;
        currentMission.data.onCompleting.RemoveListener(ChangeCurrentMission);
        
        currentMission = missionList[Array.IndexOf(missionList, currentMission)+1];

        if(currentMission.data.IsMissionCompleted) {ChangeCurrentMission(); return;}
    }

    public void Init()
    {
        currentMissions.Clear();

        RegisterMissions();
        currentMission = missionList[0];
    }
}

[System.Serializable]
public class MissionData
{
    public int count = 0;
    public int maxCount = 1;
    public UnityEvent onCompleting;

    public void AddCount(int points = 1)
    {
        count += points;

        if(count >= maxCount)
        {
            onCompleting?.Invoke();
        }
    }
    public bool IsMissionCompleted => count >= maxCount;
}
