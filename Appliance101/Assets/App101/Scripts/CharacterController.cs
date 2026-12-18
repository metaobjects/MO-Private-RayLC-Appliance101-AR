using Assets.App101.Scripts.Shared;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterController : MonoBehaviour
{
    public string CharacterID;

    public float AnimationSpeed = 2;
    public float DefaultTextSpeed = 0.05f;

    [Header("Scene Objects")]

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
    private DialogConfigController.Dialog CurrentDialog;

    private DialogConfigController DialogConfigController;
    private AudioClips AudioClips;
    private CharacterGraphics CharacterGraphics;
    private GlobalSettings GlobalSettings;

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
        GlobalSettings = FindAnyObjectByType<GlobalSettings>();

        CharacterData = DialogConfigController.GetCaracter(CharacterID);
        CurrentDialogID = CharacterData.StartDialogID;

        CharacterSprite.gameObject.SetActive(false);
        MainDialog.gameObject.SetActive(false);
        ButtonStart.gameObject.SetActive(false);
        Button1.gameObject.SetActive(false);
        Button2.gameObject.SetActive(false);
        Button1Text.HideText();
        Button2Text.HideText();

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
        if (State == States.Start)
        {
            if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                StartCoroutine(OpenDialogAndStart());
            }
        }
        if (State == States.WaitingForResponse)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                CurrentDialogID = CurrentDialog.Choices[0].NextDialogID;
                StartCoroutine(OpenNextDialog());
            }
            if (Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                CurrentDialogID = CurrentDialog.Choices[1].NextDialogID;
                StartCoroutine(OpenNextDialog());
            }
        }
#endif
    }

    private IEnumerator Appear()
    {
        State = States.Appearing;

        CharacterSprite.transform.localScale = Vector3.zero;
        CharacterSprite.Play(CharacterGraphics.GetStill(CharacterData.CharacterIdleAsset));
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
        CharacterSprite.Play(CharacterGraphics.GetVideo(CharacterData.CharacterIdleAsset));

        var t = 0f;
        ButtonStart.gameObject.SetActive(true);
        while (t < 1)
        {
            ButtonStart.Width = ButtonStartWidth * t;
            t += Time.deltaTime * AnimationSpeed * 2;
            yield return null;
        }
        ButtonStart.Width = ButtonStartWidth;
        ButtonStartText.SetText($"Talk to {CharacterData.CharacterName}");
        ButtonStartText.AnimateInText(DefaultTextSpeed);

        State = States.Start;
    }

    private IEnumerator OpenDialogAndStart()
    {
        State = States.OpeningDialog;

        var t = 1f;
        ButtonStartText.HideText();
        while (t > 0)
        {
            ButtonStart.Width = ButtonStartWidth * t;
            t -= Time.deltaTime * AnimationSpeed * 2;
            yield return null;
        }
        ButtonStart.gameObject.SetActive(false);

        t = 0f;
        MainDialog.gameObject.SetActive(true);
        MainDialog.Width = 0;
        while (t < 1)
        {
            MainDialog.Height = DialogHeight * t;
            t += Time.deltaTime * AnimationSpeed * 2;
            yield return null;
        }

        t = 0;
        MainDialog.Height = DialogHeight;
        while (t < 1)
        {
            MainDialog.Width = DialogWidth * t;
            t += Time.deltaTime * AnimationSpeed;
            yield return null;
        }
        MainDialog.Width = DialogWidth;

        StartCoroutine(ShowCurrentDialog());
    }

    private IEnumerator ShowCurrentDialog()
    {
        State = States.ChangingDialog;

#if UNITY_EDITOR
        Debug.Log($"Showing dialog {CurrentDialogID}");
#endif

        var dialog = CharacterData.DialogData[CurrentDialogID];
        CurrentDialog = dialog;

        if (dialog == null || !dialog.Text.ContainsKey(GlobalSettings.TextLanguage))
        {
            // TODO: Add error message
            yield break;
        }

        MainText.SetText(dialog.Text[GlobalSettings.TextLanguage]);

        var audio = AudioClips.GetAudioByName(CurrentDialogID, GlobalSettings.AudioLanguage);
        if (audio != null)
        {
            CharacterSprite.Play(audio);

            if (dialog.Emotions.Count == 1)
            {
                var emotion = dialog.Emotions[0];
                var textTrigger = emotion.Triggers[GlobalSettings.TextLanguage];
                var audioTrigger = emotion.Triggers[GlobalSettings.AudioLanguage];

                if(audioTrigger.Time > 0)
                {
                    CharacterSprite.Play(CharacterGraphics.GetStill(CharacterData.CharacterIdleAsset));
                }

                MainText.AnimateInText(textTrigger.Index, audioTrigger.Time, audio.length);
                CharacterSprite.Play(audioTrigger.Time, CharacterGraphics.GetVideo(emotion.EmotionAsset));
            }
            else if (dialog.Emotions.Count == 2)
            {
                Debug.LogError("TODO: More emotions per text");
            }
            else
            {
                CharacterSprite.Play(CharacterGraphics.GetStill(CharacterData.CharacterIdleAsset));
                MainText.AnimateInText(0, 0, audio.length);
            }

            yield return new WaitForSeconds(audio.length);

            var buttons = new[] { Button1, Button2 };
            var buttonTexts = new[] { Button1Text, Button2Text };

            for (var c = 0; c < dialog.Choices.Count && c < buttons.Length; c++)
            {
                var button = buttons[c];
                var text = buttonTexts[c];
                var choice = dialog.Choices[c];
                text.SetText(choice.Text[GlobalSettings.TextLanguage]);

                var t = 0f;
                button.gameObject.SetActive(true);
                button.Width = 0;
                while (t < 1)
                {
                    button.Width = ButtonWidth * t;
                    t += Time.deltaTime * AnimationSpeed * 2;
                    yield return null;
                }

                text.AnimateInText(DefaultTextSpeed);
            }
        }
        else
        {
            Debug.LogError("TODO: No audio fallback");
        }

        yield return null;

        State = States.WaitingForResponse;
    }

    private IEnumerator OpenNextDialog()
    {
        State = States.OpeningDialog;
        var buttons = new[] { Button1, Button2 };
        var buttonTexts = new[] { Button1Text, Button2Text };

        foreach (var text in buttonTexts)
        {
            text.HideText();
        }

        var t = 1f;
        ButtonStartText.HideText();
        while (t > 0)
        {
            foreach (var button in buttons)
            {
                button.Width = ButtonWidth * t;
            }
            t -= Time.deltaTime * AnimationSpeed * 2;
            yield return null;
        }
        foreach (var button in buttons)
        {
            button.gameObject.SetActive(false);
        }

        StartCoroutine(ShowCurrentDialog());
    }
}
