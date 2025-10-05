
using AYellowpaper.SerializedCollections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;




public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [SerializedDictionary("Name", "AudioClip")]
    [SerializeField] SerializedDictionary<string, AudioClip> sounds;

    [SerializedDictionary("Gategory", "Audio Names")]
    [SerializeField] SerializedDictionary<string, List<string>> gategory;

    [SerializeField] List<AudioClip> musics;
    AudioSource musicSource;

    Dictionary<string, AudioSource> loopDict = new();

    float volumeStartTimer = 0.5f;
    float volumeTimer = 0.0f;
    float volume = 1.0f;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            musicSource = gameObject.AddComponent<AudioSource>();
            AddLoop("QOL_Brew_Loop");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        AudioListener.volume = PlayerPrefs.GetInt("IsSoundMute", 0) == 0 ? 1.0f : 0.0f;
    }

    private void Update()
    {
        if (!musicSource.isPlaying)
        {
            int rand = Random.Range(0, musics.Count);
            musicSource.clip = musics[rand];
            musicSource.Play();
        }

        if (instance.volumeTimer > 0.0f)
        {
            instance.volumeTimer -= Time.deltaTime;

            // lerp
            if (PlayerManager.instance.IsSoundMute)
            {
                instance.volume = Mathf.Lerp(instance.volumeStartTimer, 0.0f, 1.0f - instance.volumeTimer / instance.volumeStartTimer);
                AudioListener.volume = instance.volume;
            }
            else
            {
                instance.volume = Mathf.Lerp(0.0f, instance.volumeStartTimer, 1.0f - instance.volumeTimer / instance.volumeStartTimer);
                AudioListener.volume = instance.volume;
            }

            if (instance.volumeTimer <= 0.0f)
            {
                AudioListener.volume = PlayerManager.instance.IsSoundMute ? 0.0f : 1.0f;
                instance.volumeTimer = 0.0f;
            }
        }
    }


    public void PlaySound(string name)
    {
        if (instance.sounds.TryGetValue(name, out var audioClip))
        {
            AudioSource.PlayClipAtPoint(audioClip, instance.transform.position);
        }
    }

    public void PlayRandomFromGategory(string name)
    {
        if (instance.gategory.TryGetValue(name, out var audioCategory))
        {
            List<string> values = Enumerable.ToList<string>(audioCategory);
            string index = values[Random.Range(0, values.Count)];
            if (instance.sounds.TryGetValue(index, out var audioClip))
            {
                AudioSource.PlayClipAtPoint(audioClip, instance.transform.position);
            }
        }
    }

    /// <summary>
    /// Add a loop Audiosource to the AudioManager
    /// The name symbolize the name of the clip and the name of the Source
    /// </summary>
    /// <param name="name">The name of the clip to play</param>
    public void AddLoop(string name)
    {
        if (instance.sounds.TryGetValue(name, out var audioClip))
        {
            instance.loopDict.Add(name, instance.gameObject.AddComponent<AudioSource>());
            instance.loopDict[name].clip = audioClip;
            instance.loopDict[name].loop = true;
        }
    }


    /// <summary>
    /// Remove the loop Audiosource from the AudioManager
    /// Stop the Source if it is playing
    /// </summary>
    /// <param name="name">The name of the Source/Clip</param>
    public void RemoveLoop(string name)
    {
        if (instance.loopDict != null)
        {
            if (instance.loopDict.TryGetValue(name, out var audioSource))
            {
                if (audioSource.isPlaying)
                {
                    audioSource.Stop();
                }

                Destroy(audioSource);
                instance.loopDict.Remove(name);
            }
        }
    }

    /// <summary>
    /// Play the loop if it is not playing
    /// </summary>
    /// <param name="name">The name of the Source/Clip</param>
    public void PlayLoop(string name)
    {
        if (instance.loopDict != null)
        {
            if (instance.loopDict.TryGetValue(name, out var audioSource))
            {
                if (!audioSource.isPlaying)
                {
                    audioSource.Play();
                }
            }
        }
    }

    /// <summary>
    /// Stop the loop
    /// </summary>
    /// <param name="name">The name of the Source/Clip</param>
    public void StopLoop(string name)
    {
        if (instance.loopDict != null)
        {
            if (instance.loopDict.TryGetValue(name, out var audioSource))
            {
                audioSource.Stop();
            }
        }
    }

    public void SwitchMute()
    {
        PlayerManager.instance.IsSoundMute = !PlayerManager.instance.IsSoundMute;
        instance.volumeTimer = instance.volumeStartTimer - instance.volumeTimer;
    }

    public void OpenLink()
    {
        Application.OpenURL("www.claudeadrien.com");
    }
}
