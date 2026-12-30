using Assets.App101.Scripts.Shared;
using System;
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

    public TextRenderController MainTextEn;
    public TextRenderController MainTextKo;
    public TextRenderController ButtonStartTextEn;
    public TextRenderController ButtonStartTextKo;
    public TextRenderController Button1TextEn;
    public TextRenderController Button1TextKo;
    public TextRenderController Button2TextEn;
    public TextRenderController Button2TextKo;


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

    private bool Init;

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
        if (Init) return;
        Init = true;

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
        Button1TextEn.HideText();
        Button1TextKo.HideText();
        Button2TextEn.HideText();
        Button2TextKo.HideText();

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

        var startDialog = CharacterData.DialogData[CharacterData.StartDialogID];

        ButtonStartTextEn.SetText(startDialog.Start[Languages.En]);
        ButtonStartTextKo.SetText(startDialog.Start[Languages.Ko]);
        ButtonStartTextEn.AnimateInText(DefaultTextSpeed);
        ButtonStartTextKo.AnimateInText(DefaultTextSpeed);

        State = States.Start;
    }

    private IEnumerator OpenDialogAndStart()
    {
        State = States.OpeningDialog;

        var t = 1f;
        ButtonStartTextEn.HideText();
        ButtonStartTextKo.HideText();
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

        MainTextEn.SetText(dialog.Text[Languages.En]);
        MainTextKo.SetText(dialog.Text[Languages.Ko]);

        var audio = AudioClips.GetAudioByName(CurrentDialogID, GlobalSettings.AudioLanguage);
        if (audio != null)
        {
            CharacterSprite.Play(audio);

            if (dialog.Emotions.Count == 1)
            {
                var emotion = dialog.Emotions[0];
                var textTriggerEn = emotion.Triggers[Languages.En];
                var textTriggerKo = emotion.Triggers[Languages.Ko];
                var audioTrigger = emotion.Triggers[GlobalSettings.AudioLanguage];

                if(audioTrigger.Time > 0)
                {
                    CharacterSprite.Play(CharacterGraphics.GetStill(CharacterData.CharacterIdleAsset));
                }

                MainTextEn.AnimateInText(textTriggerEn.Index, audioTrigger.Time, audio.length);
                MainTextKo.AnimateInText(textTriggerKo.Index, audioTrigger.Time, audio.length);
                CharacterSprite.Play(audioTrigger.Time, CharacterGraphics.GetVideo(emotion.EmotionAsset));
            }
            else if (dialog.Emotions.Count == 2)
            {
                Debug.LogError("TODO: More emotions per text");
            }
            else
            {
                CharacterSprite.Play(CharacterGraphics.GetStill(CharacterData.CharacterIdleAsset));
                MainTextEn.AnimateInText(0, 0, audio.length);
                MainTextKo.AnimateInText(0, 0, audio.length);
            }

            yield return new WaitForSeconds(audio.length);

            var buttons = new[] { Button1, Button2 };
            var buttonTextsEn = new[] { Button1TextEn, Button2TextEn };
            var buttonTextsKo = new[] { Button1TextKo, Button2TextKo };

            for (var c = 0; c < dialog.Choices.Count && c < buttons.Length; c++)
            {
                var button = buttons[c];
                var textEn = buttonTextsEn[c];
                var textKo = buttonTextsKo[c];
                var choice = dialog.Choices[c];
                textEn.SetText(choice.Text[Languages.En]);
                textKo.SetText(choice.Text[Languages.Ko]);

                var t = 0f;
                button.gameObject.SetActive(true);
                button.Width = 0;
                while (t < 1)
                {
                    button.Width = ButtonWidth * t;
                    t += Time.deltaTime * AnimationSpeed * 2;
                    yield return null;
                }

                textEn.AnimateInText(DefaultTextSpeed);
                textKo.AnimateInText(DefaultTextSpeed);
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
        var buttonTexts = new[] { Button1TextEn, Button2TextEn, Button1TextKo, Button2TextKo };

        foreach (var text in buttonTexts)
        {
            text.HideText();
        }

        var t = 1f;
        ButtonStartTextEn.HideText();
        ButtonStartTextKo.HideText();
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

    public void QrCode(Transform qrPosition, Vector3 offsetDialog, Vector3 rotateDialog, Vector3 offsetSprite)
    {
        if (State != States.Waiting) return;
        Start();

        this.transform.position = qrPosition.position;
        this.transform.rotation = qrPosition.rotation;

        StartCoroutine(Appear());
    }
}
