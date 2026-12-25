using UnityEngine;

[CreateAssetMenu(fileName = "Mission", menuName = "Custom/Mission")]
public class Mission : ScriptableObject
{
    public string id;
    public MissionData data;
}
