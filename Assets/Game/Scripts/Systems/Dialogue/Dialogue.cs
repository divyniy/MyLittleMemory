using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Dialogue", menuName = "Custom/Dialogue")]
public class Dialogue : ScriptableObject
{
    public DialogueNode[] nodes;

    public DialogueNode GetNode(int id, List<string> keyAttributes)
    {
        if(id >= nodes.Length)
        {
            throw new System.Exception($"id: {id} > length; {nodes.Length}");
        }
        if(!keyAttributes.Contains(nodes[id].keyRequired))
        {
            return null;
        }
        return nodes[id];
    }
}

[System.Serializable]
public class DialogueNode
{
    public string phrase;
    public string author;
    public string keyRequired;
    public int nextId;
    public DialogueOption[] options;
}

[System.Serializable]
public class DialogueOption
{
    public string text;
    public int nextId;
}
