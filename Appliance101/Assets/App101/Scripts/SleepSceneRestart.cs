using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SleepSceneRestart : MonoBehaviour
{
    public double HeadsetInactiveTime = 10;
    private bool HasBeenPaused;
    private DateTime HeadsetPausedTime;

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            // Screen is OFF
            HasBeenPaused = true;
            HeadsetPausedTime = System.DateTime.Now;
        }
        else
        {
            // Screen is ON 
            if (HasBeenPaused)
            {
                var idleTime = System.DateTime.Now - HeadsetPausedTime;
                if (idleTime.TotalSeconds > HeadsetInactiveTime)
                {
                    SceneManager.LoadScene(0);
                }
            }
            HasBeenPaused = false;
        }
    }
}
