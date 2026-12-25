using UnityEngine;

[CreateAssetMenu(fileName = "SceneObjectActionSample", menuName = "Custom/Actions/SceneObjectActionSample")]
public class SceneObjectActionSample : ActionData
{
    [SerializeField] private string text;
    public override void Act(Transform[] arguments)
    {
        ServiceLocator.GetService<GUIManager>().SetDescription(text);
    }
}
