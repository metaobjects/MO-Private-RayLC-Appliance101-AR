using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DisplayLogs : MonoBehaviour
{
    public TMP_Text Text;

    public Queue<string> Display = new Queue<string>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Text.text = "";
    }

    void OnEnable()
    {
        Application.logMessageReceived += HandleLog;
    }

    void OnDisable()
    {
        Application.logMessageReceived -= HandleLog;
    }

    void HandleLog(string logString, string stackTrace, LogType type)
    {
        Display.Enqueue("[" + type + "] : " + logString);
        if (type == LogType.Exception)
            Display.Enqueue(stackTrace);
        while (Display.Count > 15)
            Display.Dequeue();

        Text.text = string.Join('\n', Display);
    }
}
