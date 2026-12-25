using System.Collections.Generic;
using System.Linq;
using Common.Text;
using TMPro;
using UnityEngine;
using DG.Tweening;
using System.Collections;

public class GUIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI[] texts;
    /// <summary>
    /// 0 - description
    /// 1 - dialogues
    /// </summary>
    private Dictionary<TextMeshProUGUI, TextEngine> labels = new Dictionary<TextMeshProUGUI, TextEngine>();
    private Coroutine playingCoroutine;

    private void Start()
    {
        for(int i =0; i< texts.Length; i++)
        {
            labels.Add(texts[i], new TextEngine(texts[i]));
        }
    }

    private void Update()
    {
        foreach(TextEngine text in labels.Values)
        {
            text.Update();
        }
    }

    public void SetDescription(string description)
    {
        if(playingCoroutine != null)
            StopCoroutine(playingCoroutine);

        TextEngine engine = labels.Values.ElementAt(0);
        playingCoroutine = StartCoroutine(engine.PrintText(engine.Parse(description), 0.05f));

        StartCoroutine(ClearText(0, description.Length * 0.05f + 5));
    }

    private IEnumerator ClearText(int index, float delay)
    {
        yield return new WaitForSeconds(delay);

        TextMeshProUGUI text = labels.Keys.ElementAt(index);
        text.DOColor(new Color(0,0,0,0), 0.5f).OnComplete(() =>
        {
            text.text = "";
            text.DOColor(new Color(1,1,1,1), 0.05f);
        });
    }
}
