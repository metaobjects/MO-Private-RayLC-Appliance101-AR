using Assets.App101.Scripts.Shared;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterController : MonoBehaviour
{
    public string CharacterID;

    public CharacterSpriteController CharacterSprite;

    public BoxSize MainDialog;
    public BoxSize ButtonStart;
    public BoxSize Button1;
    public BoxSize Button2;

    public TextRenderController MainText;
    public TextRenderController ButtonStartText;
    public TextRenderController Button1Text;
    public TextRenderController Button2Text;

    private States State = States.Waiting;

    private string CurrentDialogID;

    private DialogConfigController DialogConfigController;
    private AudioClips AudioClips;
    private CharacterGraphics CharacterGraphics;

    private DialogConfigController.Dialogs CharacterData;

    private Vector3 SpriteSize;
    private float DialogWidth;
    private float DialogHeight;
    private float ButtonStartWidth;
    private float ButtonStartHeight;
    private float ButtonWidth;
    private float ButtonHeight;

    private enum States
    {
        Waiting,
        Appearing,
        Start,
        OpeningDialog,
        ChangingDialog,
        WaitingForResponse
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DialogConfigController = FindAnyObjectByType<DialogConfigController>();
        AudioClips = FindAnyObjectByType<AudioClips>();
        CharacterGraphics = FindAnyObjectByType<CharacterGraphics>();

        CharacterData = DialogConfigController.GetCaracter(CharacterID);

        CharacterSprite.gameObject.SetActive(false);
        MainDialog.gameObject.SetActive(false);
        ButtonStart.gameObject.SetActive(false);
        Button1.gameObject.SetActive(false);
        Button2.gameObject.SetActive(false);

        SpriteSize = CharacterSprite.transform.localScale;
        DialogWidth = MainDialog.Width;
        DialogHeight = MainDialog.Height;
        ButtonStartWidth = ButtonStart.Width;
        ButtonStartHeight = ButtonStart.Height;
        ButtonWidth = Button1.Width;
        ButtonHeight = Button1.Height;
    }

    // Update is called once per frame
    void Update()
    {
#if UNITY_EDITOR
        if (State == States.Waiting)
        {
            if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                StartCoroutine(Appear());
            }
        }
        else if (State == States.Start)
        {
            if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                StartCoroutine(OpenDialogAndStart());
            }
        }
#endif
    }

    private IEnumerator Appear()
    {
        State = States.Appearing;

        CharacterSprite.transform.localScale = Vector3.zero;
        CharacterSprite.Play(null, CharacterGraphics.GetStill(CharacterData.CharacterIdleAsset));
        yield return new WaitUntil(() => CharacterSprite.AnimationStarted);

        var spring = new Spring(0);
        spring.Target = 1;

        do
        {
            spring.Tick(Time.deltaTime);
            CharacterSprite.transform.localScale = SpriteSize * spring.Value;
            yield return null;
        }
        while (spring.Moving);

        CharacterSprite.transform.localScale = SpriteSize;
        CharacterSprite.Play(CharacterGraphics.GetVideo(CharacterData.CharacterIdleAsset), null);

        var t = 0f;
        ButtonStart.gameObject.SetActive(true);
        while (t < 1)
        {
            ButtonStart.Width = ButtonStartWidth * t;
            t += Time.deltaTime * 2;
            yield return null;
        }
        ButtonStart.Width = ButtonStartWidth;
        ButtonStartText.SetText($"Talk to {CharacterData.CharacterName}");
        ButtonStartText.AnimateInText(0.05f);

        State = States.Start;
    }

    private IEnumerator OpenDialogAndStart()
    {
        var t = 1f;
        ButtonStartText.HideText();
        while (t > 0)
        {
            ButtonStart.Width = ButtonStartWidth * t;
            t -= Time.deltaTime * 2;
            yield return null;
        }
        ButtonStart.gameObject.SetActive(false);

        t = 0f;
        MainDialog.gameObject.SetActive(true);
        MainDialog.Width = 0;
        while (t < 1)
        {
            MainDialog.Height = DialogHeight * t;
            t += Time.deltaTime * 2;
            yield return null;
        }

        t = 0;
        MainDialog.Height = DialogHeight;
        while (t < 1)
        {
            MainDialog.Width = DialogWidth * t;
            t += Time.deltaTime;
            yield return null;
        }
        MainDialog.Width = DialogWidth;
    }

    private IEnumerator ShowNextDialog()
    {
        yield return null;
    }
}
