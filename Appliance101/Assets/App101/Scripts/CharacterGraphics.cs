using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class CharacterGraphics : MonoBehaviour
{
    public Texture[] StillGraphics;
    public VideoClip[] MotionGraphics;

    private Dictionary<string, Texture> StillGraphicIndex;
    private Dictionary<string, VideoClip> MotionGraphicIndex;

    public Texture GetStill(string name)
    {
        if (StillGraphicIndex == null)
        {
            StillGraphicIndex = new Dictionary<string, Texture>();
            foreach (var still in StillGraphics)
            {
                StillGraphicIndex.Add(still.name, still);
            }
        }

        return StillGraphicIndex[name];
    }
    public VideoClip GetVideo(string name)
    {
        if (MotionGraphicIndex == null)
        {
            MotionGraphicIndex = new Dictionary<string, VideoClip>();
            foreach (var movie in MotionGraphics)
            {
                MotionGraphicIndex.Add(movie.name, movie);
            }
        }

        return MotionGraphicIndex[name];
    }
}
