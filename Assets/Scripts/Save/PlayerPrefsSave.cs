using System;
using UnityEngine;

public class PlayerPrefsSave : ISaveSystem
{
    public void SaveData(PlayerData data, Action<bool> onComplete = null)
    {
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString("saveWord", json);
        onComplete?.Invoke(true);
    }
 
    public void LoadData(Action<PlayerData> onComplete)
    {
        string json = PlayerPrefs.GetString("saveWord", "");
 
        PlayerData data;
        if (string.IsNullOrEmpty(json))
        {
            data = new PlayerData();
        }
        else
        {
            data = JsonUtility.FromJson<PlayerData>(json) ?? new PlayerData();
        }
 
        onComplete?.Invoke(data);
    }
}
