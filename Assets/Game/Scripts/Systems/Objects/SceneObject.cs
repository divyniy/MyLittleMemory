using UnityEngine;

public class SceneObject : MonoBehaviour, ISceneObject
{
    [SerializeField] private Transform[] arguments;
    [SerializeField] private ActionData[] data;
    public void Interact()
    {
        foreach(ActionData action in data)
        {
            action.Act(arguments);
        }
    }
}

public interface ISceneObject
{
    public void Interact();
}
public interface IAction
{
    public void Act(Transform[] arguments);
}

public class ActionData : ScriptableObject, IAction
{
    public virtual void Act(Transform[] arguments)
    {
        
    }
}