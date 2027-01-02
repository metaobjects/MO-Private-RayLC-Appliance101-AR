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

    public Transform DialogOffset;
    public Transform SpriteOffset;

    public BoxSize MainDialog;
    public ButtonInteractor ButtonStart;
    public ButtonInteractor Button1;
    public ButtonInteractor Button2;

    public TextRenderController MainTextEn;
    public TextRenderController MainTextKo;


    private States State = States.Waiting;

    private string CurrentDialogID;
    private DialogConfigController.Dialog CurrentDialog;

    private MetaFingertipReader MetaFingertipReader;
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

    private Vector3 DialogOffsetPosition;
    private Vector3 DialogOffsetRotation;
    private Vector3 SpriteOffsetPosition;

    private bool Init;

    private enum States
    {
        Waiting,
        Appearing,
        Start,
        OpeningDialog,
        ChangingDialog,
        WaitingForResponse,
        Finished,
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Init) return;
        Init = true;

        MetaFingertipReader = FindAnyObjectByType<MetaFingertipReader>();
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
        Button1.TextEn.HideText();
        Button1.TextKo.HideText();
        Button2.TextEn.HideText();
        Button2.TextKo.HideText();

        SpriteSize = CharacterSprite.transform.localScale;
        DialogWidth = MainDialog.Width;
        DialogHeight = MainDialog.Height;
        ButtonStartWidth = ButtonStart.Button.Width;
        ButtonStartHeight = ButtonStart.Button.Height;
        ButtonWidth = Button1.Button.Width;
        ButtonHeight = Button1.Button.Height;

        DialogOffsetPosition = DialogOffset.localPosition;
        DialogOffsetRotation = DialogOffset.localEulerAngles;
        SpriteOffsetPosition = SpriteOffset.localPosition;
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

        switch (State)
        {
            case States.Start:
                var buttonPress = MetaFingertipReader.CheckColliders(ButtonStart.Collider);
                if (ButtonStart.IsHover)
                {
                    if (buttonPress != 0)
                    {
                        if (ButtonStart.IsActive)
                        {
                            StartCoroutine(OpenDialogAndStart());
                        }
                        ButtonStart.HoverOut();
                    }
                }
                else
                {
                    if (buttonPress == 0)
                    {
                        ButtonStart.HoverOver();
                    }
                }
                break;

            case States.WaitingForResponse:
                var buttonPresses = MetaFingertipReader.CheckColliders(Button1.Collider, Button2.Collider);
                if (buttonPresses < 0)
                {
                    if (Button1.IsHover)
                    {
                        if (Button1.IsActive)
                        {
                            CurrentDialogID = CurrentDialog.Choices[0].NextDialogID;
                            StartCoroutine(OpenNextDialog());
                            Button2.HoverOut();
                        }
                        Button1.HoverOut();
                    }
                    else if (Button2.IsHover)
                    {
                        if (Button2.IsActive)
                        {
                            CurrentDialogID = CurrentDialog.Choices[1].NextDialogID;
                            StartCoroutine(OpenNextDialog());
                            Button1.HoverOut();
                        }
                        Button2.HoverOut();
                    }
                }
                else
                {
                    if (buttonPresses == 0) Button1.HoverOver();
                    if (buttonPresses == 1) Button2.HoverOver();
                }
                break;
        }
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
            ButtonStart.Button.Width = ButtonStartWidth * t;
            t += Time.deltaTime * AnimationSpeed * 2;
            yield return null;
        }
        ButtonStart.Button.Width = ButtonStartWidth;

        var startDialog = CharacterData.DialogData[CharacterData.StartDialogID];

        yield return null;
        ButtonStart.TextEn.SetText(startDialog.Start[Languages.En]);
        ButtonStart.TextKo.SetText(startDialog.Start[Languages.Ko]);
        yield return null;
        ButtonStart.TextEn.AnimateInText(DefaultTextSpeed);
        ButtonStart.TextKo.AnimateInText(DefaultTextSpeed);

        State = States.Start;
    }

    private IEnumerator OpenDialogAndStart()
    {
        State = States.OpeningDialog;

        var t = 1f;
        ButtonStart.TextEn.HideText();
        ButtonStart.TextKo.HideText();
        while (t > 0)
        {
            ButtonStart.Button.Width = ButtonStartWidth * t;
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
        var activeChoices = 0;

#if UNITY_EDITOR
        Debug.Log($"Showing dialog {CurrentDialogID}");
#endif

        var dialog = CharacterData.DialogData[CurrentDialogID];
        CurrentDialog = dialog;

        yield return null;
        MainTextEn.SetText(dialog.Text[Languages.En]);
        MainTextKo.SetText(dialog.Text[Languages.Ko]);
        yield return null;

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

                if (audioTrigger.Time > 0)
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
            var buttonTextsEn = new[] { Button1.TextEn, Button2.TextEn };
            var buttonTextsKo = new[] { Button1.TextKo, Button2.TextKo };

            for (var c = 0; c < dialog.Choices.Count && c < buttons.Length; c++)
            {
                var button = buttons[c];
                var textEn = buttonTextsEn[c];
                var textKo = buttonTextsKo[c];
                var choice = dialog.Choices[c];

                yield return null;
                textEn.SetText(choice.Text[Languages.En]);
                textKo.SetText(choice.Text[Languages.Ko]);
                yield return null;

                var t = 0f;
                button.gameObject.SetActive(true);
                button.Button.Width = 0;
                while (t < 1)
                {
                    button.Button.Width = ButtonWidth * t;
                    t += Time.deltaTime * AnimationSpeed * 2;
                    yield return null;
                }
                button.Button.Width = ButtonWidth;

                textEn.AnimateInText(DefaultTextSpeed);
                textKo.AnimateInText(DefaultTextSpeed);
                activeChoices++;
            }
        }
        else
        {
            Debug.LogError("TODO: No audio fallback");
        }

        yield return null;

        State = activeChoices > 0 ? States.WaitingForResponse : States.Finished;
    }

    private IEnumerator OpenNextDialog()
    {
        State = States.OpeningDialog;
        var buttons = new[] { Button1, Button2 };
        var buttonTexts = new[] { Button1.TextEn, Button2.TextEn, Button1.TextKo, Button2.TextKo };

        foreach (var text in buttonTexts)
        {
            text.HideText();
        }

        var t = 1f;
        ButtonStart.TextEn.HideText();
        ButtonStart.TextKo.HideText();
        while (t > 0)
        {
            foreach (var button in buttons)
            {
                button.Button.Width = ButtonWidth * t;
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

        DialogOffset.localPosition = DialogOffsetPosition + offsetDialog;
        DialogOffset.localEulerAngles = DialogOffsetRotation + rotateDialog;
        SpriteOffset.localPosition = SpriteOffsetPosition + offsetSprite;

        StartCoroutine(Appear());
    }
}
