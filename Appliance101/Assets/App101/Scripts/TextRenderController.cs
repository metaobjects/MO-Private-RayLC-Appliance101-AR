using System.Collections;
using TMPro;
using UnityEngine;

public class TextRenderController : MonoBehaviour
{
    public Transform TextAnchor;

    public float HoverDistance = 0.002f;

    public TextMeshPro TextMeshPro;

    private GlobalSettings GlobalSettings;

    private GlobalSettings GetGlobalSettings()
    {
        if(GlobalSettings == null) GlobalSettings = FindAnyObjectByType<GlobalSettings>();
        return GlobalSettings;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Restart();
    }

    // Update is called once per frame
    void Update()
    {
        TextMeshPro.transform.position = TextAnchor.position;
        TextMeshPro.transform.localPosition += new Vector3(0, HoverDistance, 0);
    }

    public void Restart()
    {
        HideText();
        var gs = GetGlobalSettings();
        switch (gs.TextLanguage.ToLowerInvariant())
        {
            case "en":
                TextMeshPro.font = gs.EnFont;
                break;
            case "ko":
                TextMeshPro.font = gs.KoFont;
                break;
            case "zh":
                TextMeshPro.font = gs.ZhFont;
                break;
        }
    }
    public void HideText()
    {
        TextMeshPro.maxVisibleCharacters = 0;
    }

    public void SetText(string text)
    {
        Restart();
        TextMeshPro.text = text;
    }

    public void AnimateInText(float timePerCharacter)
    {
        StartCoroutine(DoAnimateInText(timePerCharacter));
    }

    public void AnimateInText(int midpointCharacter, float midpointTime, float endTime)
    {
        StartCoroutine(DoAnimateInText(midpointCharacter, midpointTime, endTime));
    }

    public IEnumerator DoAnimateInText(float timePerCharacter)
    {
        yield return null;
        for (var i = 0; i < TextMeshPro.textInfo.characterCount; i++)
        {
            TextMeshPro.maxVisibleCharacters = i + 1;
            yield return new WaitForSeconds(timePerCharacter);
        }
        TextMeshPro.maxVisibleCharacters = int.MaxValue;
    }

    public IEnumerator DoAnimateInText(int midpointCharacter, float midpointTime, float endTime)
    {
        yield return null;
        var chr = 0;
        var time = 0f;
        var timePerCharacter = 0f;

        if (midpointCharacter > 0 && midpointTime > 0)
        {
            timePerCharacter = midpointTime / midpointCharacter;
            while (chr < midpointCharacter) 
            { 
                TextMeshPro.maxVisibleCharacters = chr + 1;
                yield return new WaitForSeconds(timePerCharacter);
                chr++;
            }
            time = midpointTime;
        }

        timePerCharacter = (endTime - time) / (TextMeshPro.textInfo.characterCount - chr);
        while (chr < TextMeshPro.textInfo.characterCount)
        {
            TextMeshPro.maxVisibleCharacters = chr + 1;
            yield return new WaitForSeconds(timePerCharacter);
            chr++;
        }
        TextMeshPro.maxVisibleCharacters = int.MaxValue;
    }
}
