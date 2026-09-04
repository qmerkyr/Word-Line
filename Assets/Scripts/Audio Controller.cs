using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AudioController : MonoBehaviour
{
    public static AudioController instance;
    [SerializeField]
    private List<AudioData> audioData;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(gameObject);
        }
        SaveManager.OnChangeSound+= MuteSound;
        
        MuteSound(SaveManager.Instance.GetSound());
    }

    public void PlaySound(AudioType type)
    {
        AudioData audio = audioData.Where(x => x.type == type).FirstOrDefault();
        if (audio != null)
        {
            audio.audioSource.Play();
        }
    }

    public void MuteSound(bool value)
    {
        foreach (var item in audioData)
        {
            item.audioSource.mute = !value;
        }
    }

    private void OnDestroy()
    {
        SaveManager.OnChangeSound-= MuteSound;
    }
}


[System.Serializable]
public class AudioData
{
    public AudioSource audioSource;
    public AudioType type;
}
public enum AudioType
{
    lineComplated,winRound, backgroundMusic
}

