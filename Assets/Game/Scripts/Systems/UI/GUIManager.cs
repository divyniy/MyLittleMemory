using System.Collections.Generic;
using System.Linq;
using Common.Text;
using TMPro;
using UnityEngine;
using DG.Tweening;
using System.Collections;

public class GUIManager : MonoBehaviour, IService
{
    [SerializeField] private TextMeshProUGUI[] texts;
    /// <summary>
    /// 0 - description
    /// 1 - dialogue's phrases
    /// 2 - dialogue's name
    /// </summary>
    [SerializeField] private RectTransform[] panels;
    private Dictionary<TextMeshProUGUI, TextEngine> labels = new Dictionary<TextMeshProUGUI, TextEngine>();
    private Coroutine playingCoroutine;

    [SerializeField] private Transform point;
    [SerializeField] private GameObject optionGameObject;
    private Vector2 panelTargetPos;

    public void Init()
    {
        for(int i =0; i< texts.Length; i++)
        {
            labels.Add(texts[i], new TextEngine(texts[i]));
        }

        panelTargetPos = panels[1].anchoredPosition;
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
    public Coroutine PlayText(int index, string text)
    {
        TextEngine engine = labels[texts[index]];
        return StartCoroutine(engine.PrintText(engine.Parse(text), 0.05f));
    }
    public void SetText(int index, string text)
    {
        texts[index].text = text;
    }
    public void ResetText(int index, Coroutine tine)
    {
        StopCoroutine(tine);
        texts[index].text = "";
    }
    public Transform GetTextTransform(int index)
    {
        return texts[index].transform;
    }
    public string GetText(int index)
    {
        return texts[index].text;
    }
    public void RemoveAllOptions()
    {
        foreach(Transform child in point)
        {
            Destroy(child.gameObject);
        }
    }
    public void ShowDialogue()
    {
        RectTransform dialoguePanel = panels[1];

        CanvasGroup group = dialoguePanel.GetComponent<CanvasGroup>();
        if(group == null)
        {
            group = dialoguePanel.gameObject.AddComponent<CanvasGroup>();
        }

        group.DOKill();
        dialoguePanel.gameObject.SetActive(true);

        // fade in: окно мягко проявляется целиком — и фон, и тексты
        group.alpha = 0f;
        group.DOFade(1f, 0.4f).SetEase(Ease.OutCubic);
    }

    public void HideDialogue()
    {
        RectTransform dialoguePanel = panels[1];

        CanvasGroup group = dialoguePanel.GetComponent<CanvasGroup>();
        if(group == null)
        {
            group = dialoguePanel.gameObject.AddComponent<CanvasGroup>();
        }

        group.DOKill();

        // fade out: тихо растворяется — и только потом выключается
        group.DOFade(0f, 0.3f).SetEase(Ease.InCubic)
            .OnComplete(() => dialoguePanel.gameObject.SetActive(false));
    }

    public void SpawnOption(string option)
    {
        TextMeshProUGUI text = Instantiate(optionGameObject, point).GetComponentInChildren<TextMeshProUGUI>();
        text.text = option;

        // pop-in: плавное выплывание + мягкое проявление
        text.transform.localScale = Vector3.zero;
        text.alpha = 0f;

        text.transform.DOScale(Vector3.one, 0.4f).SetEase(Ease.OutCubic);
        text.DOFade(1f, 0.2f);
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
