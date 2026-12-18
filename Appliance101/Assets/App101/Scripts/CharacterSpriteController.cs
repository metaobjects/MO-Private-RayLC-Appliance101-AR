using System.Collections;
using UnityEngine;
using UnityEngine.Video;

[RequireComponent(typeof(Renderer))]
[RequireComponent(typeof(VideoPlayer))]
[RequireComponent(typeof(AudioSource))]
public class CharacterSpriteController : MonoBehaviour
{
    public int TextureSize;
    public bool AnimationStarted { get; private set; }

    private bool Started;
    private Renderer Renderer;
    private VideoPlayer VideoPlayer;
    private RenderTexture RenderTexture;
    private AudioSource AudioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Started = true;
        Renderer = GetComponent<Renderer>();
        VideoPlayer = GetComponent<VideoPlayer>();
        AudioSource = GetComponent<AudioSource>();
        RenderTexture = new RenderTexture(TextureSize * 2, TextureSize, 32);
        VideoPlayer.renderMode = VideoRenderMode.RenderTexture;
        VideoPlayer.targetTexture = RenderTexture;
        VideoPlayer.audioOutputMode = VideoAudioOutputMode.None;
        VideoPlayer.isLooping = false;
        VideoPlayer.skipOnDrop = false;
    }


    public void Play(float delay, VideoClip video, Texture still)
    {
        StartCoroutine(DelayPlay(delay, video, still));
    }
    public void Play(float delay, Texture still)
    {
        Play(delay, null, still);
    }
    public void Play(float delay, VideoClip video)
    {
        Play(delay, video, null);
    }
    public void Play(float delay, CharacterGraphics.StillAndVideo stillAndVideo)
    {
        Play(delay, stillAndVideo.Video, stillAndVideo.Still);
    }

    public void Play(VideoClip video, Texture still)
    {
        if (!Started) Start();
        gameObject.SetActive(true);
        AnimationStarted = false;
        StopAllCoroutines();
        StartCoroutine(ShowClip(video, still));
    }
    public void Play(Texture still)
    {
        Play(null, still);
    }
    public void Play(VideoClip video)
    {
        Play(video, null);
    }
    public void Play(CharacterGraphics.StillAndVideo stillAndVideo)
    {
        Play(stillAndVideo.Video, stillAndVideo.Still);
    }

    public void Play(AudioClip audio)
    {
        AudioSource.Stop();
        AudioSource.clip = audio;
        AudioSource.loop = false;
        AudioSource.Play();
    }

    private IEnumerator DelayPlay(float delay, VideoClip video, Texture still)
    {
        yield return new WaitForSeconds(delay);
        Play(video, still);
    }

    private IEnumerator ShowClip(VideoClip video, Texture still)
    {
        if (video != null)
        {
            VideoPlayer.Stop();
            VideoPlayer.clip = video;
            VideoPlayer.Play();
            yield return null;

            var t = 0f;
            while (t < 1 && VideoPlayer.time == 0)
            {
                t += Time.deltaTime;
                yield return null;
            }

            Renderer.material.SetTexture("_MainTx", RenderTexture);
            Renderer.material.SetInt("_SplitAlpha", 1);
            AnimationStarted = true;

            while (VideoPlayer.isPlaying)
            {
                yield return null;
            }
        }

        if (still != null)
        {
            Renderer.material.SetTexture("_MainTx", still);
            Renderer.material.SetInt("_SplitAlpha", 0);
            AnimationStarted = true;
            yield return null;
        }

        AnimationStarted = true;
    }
}
