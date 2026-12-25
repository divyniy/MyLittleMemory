using UnityEngine;
using DG.Tweening;

[CreateAssetMenu(fileName = "SceneObjectMission", menuName = "Custom/Actions/SceneObjectMission")]
public class SceneObjectMission : ActionData
{
    [SerializeField] private string id;
    public override void Act(Transform[] arguments)
    {   
        ServiceLocator.GetService<IMissionManager>().AddPointById(id);
        Debug.Log("Mission acted");
    }
}