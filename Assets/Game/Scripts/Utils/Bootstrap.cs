using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private GUIManager gui;
    [SerializeField] private MissionManager mission;
    [SerializeField] private PlayerController controller;
    [SerializeField] private DialogueManager dialogue;
    private void Awake()
    {
        ServiceLocator.Clear();
        
        ServiceLocator.Register(controller);
        ServiceLocator.Register(dialogue);
        ServiceLocator.Register(gui);
        ServiceLocator.Register<IMissionManager>(mission);

        controller.Init();
        mission.Init();
        dialogue.Init();
        gui.Init();
    }
}
