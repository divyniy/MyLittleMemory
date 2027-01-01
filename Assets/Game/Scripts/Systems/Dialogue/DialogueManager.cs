using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using DG.Tweening;
using UnityEditor.Experimental.GraphView;
using UnityEngine.Events;
using System.Linq;
using System;
public class DialogueManager : MonoBehaviour, IService
{
    [SerializeField] private Dialogue dialogue;
    private GUIManager manager;
    private Coroutine dialogueCourtine;
    private bool isPlaying;

    private int chosenIndex = -1;

    public void Init()
    {
        DialoguePlayerState.ResetKeys();
        manager = ServiceLocator.GetService<GUIManager>();
    }

    public void StartDialogue(Dialogue dialogue)
    {
        ServiceLocator.GetService<PlayerController>().SetFreeze();
        isPlaying = true;

        manager.ShowDialogue();
        PlayDialogue(dialogue);
    }
    private void EndDialogue()
    {
        isPlaying = false;
        manager.HideDialogue();
        ServiceLocator.GetService<PlayerController>().SetFreeze();
    }
    private void Start()
    {
        StartDialogue(dialogue);
    }

    private void PlayDialogue(Dialogue dialogue)
    {
        StartCoroutine(ChangeNode(dialogue.nodes[0], dialogue));
    }

    private IEnumerator ChangeNode(DialogueNode node, Dialogue dialogue)
    {
        dialogueCourtine = manager.PlayText(1, node.phrase);

        if(manager.GetText(2) != node.author)
            manager.GetTextTransform(2).DOPunchScale(Vector3.one, 0.1f);

        manager.SetText(2, node.author);

        DialogueNode next;

        if(node.options.Length > 0)
        {
            for(int i = 0; i < node.options.Length; i++)
            {
                manager.SpawnOption(node.options[i].text);
            }

            while(chosenIndex == -1 || chosenIndex > node.options.Length - 1)
            {
                yield return null;
            }

            next = GetNextNode(dialogue, node.options[chosenIndex].nextId);
        }
        else
        {
            yield return WaitForCleanClick();

            next = GetNextNode(dialogue, node.nextId);
        }

        ResetNode(node);
        manager.RemoveAllOptions();

        if(next != null)
        {
            StartCoroutine(ChangeNode(next, dialogue));
        }
        else
        {
            EndDialogue();
            StopAllCoroutines();
        }
    }

    private void ResetNode(DialogueNode node)
    {
        manager.ResetText(1, dialogueCourtine);
        dialogueCourtine = null;

        manager.SetText(1, node.phrase);

        // сброс ДО запуска следующей ноды — иначе старый выбор
        // мгновенно «прожимает» новую развилку
        chosenIndex = -1;
    }

    private DialogueNode GetNextNode(Dialogue dialogue, int id)
    {
        if(id < 0 || id >= dialogue.nodes.Length)
        {
            return null;
        }

        DialogueNode next = dialogue.nodes[id];

        if(!IsNodeAccessible(next))
        {
            return null;
        }

        return next;
    }

    private bool IsNodeAccessible(DialogueNode node)
    {
        return string.IsNullOrEmpty(node.keyRequired)
            || DialoguePlayerState.KeysContainsKey(node.keyRequired);
    }

    private void Update()
    {
        if(!isPlaying) return;

        for(int i = 0; i<3; i++)
        {
            if(Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                chosenIndex = i;
            }
        }
    }
    private IEnumerator WaitForCleanClick()
    {
        while(!Input.GetKeyDown(KeyCode.Space))
        {
            yield return null;
        }

        while(!Input.GetKeyUp(KeyCode.Space))
        {
            yield return null;
        }
    }

}


public static class DialoguePlayerState
{
    private static List<string> keys;

    public static void ResetKeys()
    {
        keys = new List<string>();
    }
    public static void AddKey(string key)
    {
        keys.Add(key);
    }
    public static bool KeysContainsKey(string key)
    {
        return keys.Contains(key);
    }
}
