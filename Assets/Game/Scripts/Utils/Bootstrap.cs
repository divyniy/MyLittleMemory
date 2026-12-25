using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private GUIManager gui;
    [SerializeField] private MissionManager mission;
    private void Awake()
    {
        ServiceLocator.Clear();
        
        ServiceLocator.Register(gui);
        ServiceLocator.Register<IMissionManager>(mission);

        mission.Init();
    }
}
