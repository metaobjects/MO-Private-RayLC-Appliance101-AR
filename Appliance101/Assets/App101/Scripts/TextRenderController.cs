using System.Collections;
using TMPro;
using UnityEngine;

public class TextRenderController : MonoBehaviour
{
    public Transform TextAnchor;

    public float HoverDistance = 0.002f;

    public TextMeshPro TextMeshPro;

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
    }
    public void HideText()
    {
        TextMeshPro.maxVisibleCharacters = 0;
    }

    public void SetText(string text)
    {
        TextMeshPro.text = text;
    }

    public void AnimateInText(float timePerCharacter)
    {
        StartCoroutine(DoAnimateInText(timePerCharacter));
    }

    public IEnumerator DoAnimateInText(float timePerCharacter)
    {
        for (var i = 0; i < TextMeshPro.textInfo.characterCount; i++)
        {
            TextMeshPro.maxVisibleCharacters = i + 1;
            yield return new WaitForSeconds(timePerCharacter);
        }
    }
}
