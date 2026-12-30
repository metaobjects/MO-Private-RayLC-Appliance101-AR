using Assets.App101.Scripts.Shared;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using TMPro;
using UnityEngine;
using static DialogConfigController;

public class DialogConfigController : MonoBehaviour
{
    public TextAsset XmlData;

    public string[] Languages;

    public string CharacterListFolder = @"Assets\App101\Dialogs\";

    private Dictionary<string, Dialogs> AllCharacters;

    private Dictionary<string, HashSet<char>> CharacterList;

    private bool IsInit;

    private CharacterGraphics CharacterGraphics;
    private HashSet<string> CharacterGraphicsTested;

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

        public Dictionary<string, string> Start;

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
    }

    public void Init()
    {
        if (IsInit) return;
        IsInit = true;

#if UNITY_EDITOR
        CharacterGraphics = FindAnyObjectByType<CharacterGraphics>();
        CharacterGraphicsTested = new HashSet<string>();
#endif

        CharacterList = new Dictionary<string, HashSet<char>>();
        foreach(var lang in Languages)
        {
            CharacterList.Add(lang, new HashSet<char>());
        }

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

            CheckGraphic(dialogs.CharacterIdleAsset);

            var dialogNodes = dialogsNode.SelectNodes("dialog");
            foreach (XmlNode dialogNode in dialogNodes)
            {
                var dialog = new Dialog
                {
                    DialogID = dialogNode.Attributes["id"].Value,
                    Start = new Dictionary<string, string>(),
                    Text = new Dictionary<string, string>(),
                    Emotions = new List<Emotion>(),
                    Choices = new List<Choice>()
                };

                dialogs.DialogData.Add(dialog.DialogID, dialog);

                ReadLanguageNodes(dialog.Text, dialogNode, "text");
                ReadLanguageNodes(dialog.Start, dialogNode, "start");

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

                    CheckGraphic(emotion.EmotionAsset);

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

                    ReadLanguageNodes(choice.Text, choiceNode);
                }
            }
        }

#if UNITY_EDITOR
        foreach(var chars in CharacterList)
        {
            var filename = Path.Combine(CharacterListFolder, chars.Key + ".txt");
            Debug.Log("Created file " + filename);
            File.WriteAllText(filename, string.Join("", chars.Value));
        }
#endif
    }

    private void ReadLanguageNodes(IDictionary<string, string> dictionary, XmlNode containingNode, string tagName)
    {
        var textNodes = containingNode.SelectNodes(tagName);
        foreach (XmlNode textNode in textNodes)
        {
            ReadLanguageNodes(dictionary, textNode);
        }
    }

    private void ReadLanguageNodes(IDictionary<string, string> dictionary, XmlNode parentNode)
    {
        for (var l=0; l<Languages.Length; l++ )
        {
            var lang = Languages[l];
            var langNode = parentNode.SelectSingleNode(lang);
            var txt = langNode.InnerText;
            dictionary.Add(lang, txt);
#if UNITY_EDITOR
            var hs = CharacterList[lang];
            foreach(var c in txt)
            {
                if (!hs.Contains(c)) hs.Add(c);
            }
#endif
        }
    }

    public Dialogs GetCaracter(string characterID)
    {
        Init();
        return AllCharacters[characterID];
    }

    private void CheckGraphic(string graphicName)
    {
#if UNITY_EDITOR
        if (CharacterGraphicsTested.Contains(graphicName)) return;
        CharacterGraphicsTested.Add(graphicName);
        CharacterGraphics.GetVideo(graphicName); 
#endif
    }
}
