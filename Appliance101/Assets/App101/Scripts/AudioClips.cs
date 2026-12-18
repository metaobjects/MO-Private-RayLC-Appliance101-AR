using System.Collections.Generic;
using UnityEngine;

public class AudioClips : MonoBehaviour
{
    public AudioClip[] AudioClipList;

    private Dictionary<string, AudioClip> AudioClipIndex;

    public AudioClip GetAudioByName(string name, string language)
    {
        if (AudioClipIndex == null)
        {
            AudioClipIndex = new Dictionary<string, AudioClip>();
            foreach (var clip in AudioClipList)
            {
                AudioClipIndex.Add(clip.name, clip);
            }
        }

        return AudioClipIndex[name];
    }
}
