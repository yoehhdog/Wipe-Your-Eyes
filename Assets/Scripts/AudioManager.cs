using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public AudioSource audios;
    public List<AudioClip> audioClips;
    private Dictionary<string, AudioClip> clipDictionary;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeClips();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeClips()
    {
        clipDictionary = new Dictionary<string, AudioClip>();
        foreach (AudioClip clip in audioClips)
        {
            clipDictionary[clip.name] = clip;
        }
    }

    public void PlayMusic(string clipName, bool loop = false)
    {
        if (clipDictionary.TryGetValue(clipName, out AudioClip clip))
        {
            audios.clip = clip;
            audios.loop = loop;
            audios.Play();
        }
        else
        {
            Debug.Log("Music Clip not found");
        }
    }
    
    public void StopMusic()
    {
        audios.Stop();
    }
}
