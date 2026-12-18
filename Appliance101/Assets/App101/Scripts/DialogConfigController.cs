using System;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class DialogConfigController : MonoBehaviour
{
    public TextAsset XmlData;

    public string[] Languages;

    private Dictionary<string, Dialogs> AllCharacters;

    private bool IsInit;


    public class Dialogs
    {
        public string CharacterID;
        public string CharacterName;
        public string CharacterAsset;
        public string CharacterIdleAsset;
        public string StartDialogID;

        public Dictionary<string, Dialog> DialogData;
    }

    public class Dialog
    {
        public string DialogID;

        public Dictionary<string, string> Text;

        public List<Emotion> Emotions;

        public List<Choice> Choices;
    }

    public class Emotion
    {
        public string EmotionName;
        public string EmotionAsset;

        public Dictionary<string, EmotionTrigger> Triggers;
    }

    public class EmotionTrigger
    {
        public string Text;
        public float Time;
        public int Index;
    }

    public class Choice
    {
        public string NextDialogID;
        public Dictionary<string, string> Text;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Init();
        Debug.Log(AllCharacters);
    }

    public void Init()
    {
        if (IsInit) return;
        IsInit = true;

        AllCharacters = new Dictionary<string, Dialogs>();

        var doc = new XmlDocument();

        // Load from a file path (or URL/Stream)
        doc.LoadXml(XmlData.text);

        var dialogsNodes = doc.SelectNodes("/data/dialogs");

        foreach (XmlNode dialogsNode in dialogsNodes)
        {
            var dialogs = new Dialogs
            {
                CharacterID = dialogsNode.Attributes["id"].Value,
                CharacterName = dialogsNode.Attributes["name"].Value,
                CharacterAsset = dialogsNode.Attributes["asset"].Value,
                CharacterIdleAsset = dialogsNode.Attributes["idle"].Value,
                StartDialogID = dialogsNode.Attributes["start"].Value,
                DialogData = new Dictionary<string, Dialog>()
            };

            AllCharacters.Add(dialogs.CharacterID, dialogs);

            var dialogNodes = dialogsNode.SelectNodes("dialog");
            foreach (XmlNode dialogNode in dialogNodes)
            {
                var dialog = new Dialog
                {
                    DialogID = dialogNode.Attributes["id"].Value,
                    Text = new Dictionary<string, string>(),
                    Emotions = new List<Emotion>(),
                    Choices = new List<Choice>()
                };

                dialogs.DialogData.Add(dialog.DialogID, dialog);

                var textNodes = dialogNode.SelectNodes("text");
                foreach (XmlNode textNode in textNodes)
                {
                    foreach (var lang in Languages)
                    {
                        var langNode = textNode.SelectSingleNode(lang);
                        dialog.Text.Add(lang, langNode.InnerText);
                    }
                }

                var emotionNodes = dialogNode.SelectNodes("emotion");
                foreach (XmlNode emotionNode in emotionNodes)
                {
                    var emotion = new Emotion
                    {
                        EmotionName = emotionNode.Attributes["name"].Value,
                        EmotionAsset = emotionNode.Attributes["asset"].Value,
                        Triggers = new Dictionary<string, EmotionTrigger>()
                    };
                    dialog.Emotions.Add(emotion);

                    foreach (var lang in Languages)
                    {
                        var trigger = new EmotionTrigger();
                        emotion.Triggers.Add(lang, trigger);

                        var langNode = emotionNode.SelectSingleNode(lang);
                        trigger.Text = langNode.InnerText;

                        var time = 0f;
                        var langTime = langNode.Attributes["time"];
                        if (langTime != null && !string.IsNullOrEmpty(langTime.Value)) float.TryParse(langTime.Value, out time);
                        trigger.Time = time;

                        var index = dialog.Text[lang].IndexOf(trigger.Text);
                        if (index < 0)
                        {
                            Debug.LogWarning($"Emotion trigger for {dialog.DialogID} not found: '{trigger.Text}'");
                            index = 0;
                        }
                        trigger.Index = index;
                    }
                }

                var choiceNodes = dialogNode.SelectNodes("choice");
                foreach (XmlNode choiceNode in choiceNodes)
                {
                    var choice = new Choice
                    {
                        NextDialogID = choiceNode.Attributes["next"].Value,
                        Text = new Dictionary<string, string>()
                    };
                    dialog.Choices.Add(choice);

                    foreach (var lang in Languages)
                    {
                        var langNode = choiceNode.SelectSingleNode(lang);
                        choice.Text.Add(lang, langNode.InnerText);
                    }
                }
            }
        }
    }

    public Dialogs GetCaracter(string characterID)
    {
        return AllCharacters[characterID];
    }
}
