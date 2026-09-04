using System;
using Playgama;
using UnityEngine;

public class WebGLSave: ISaveSystem
{
    private const string SaveKey = "playerData";
 
    public void SaveData(PlayerData data, Action<bool> onComplete = null)
    {
        string json = JsonUtility.ToJson(data);
 
        Bridge.storage.Set(SaveKey, json, success =>
        {
            if (!success)
            {
                Debug.LogWarning("Playgama Storage: не удалось сохранить данные");
            }
            onComplete?.Invoke(success);
        });
    }
 
    public void LoadData(Action<PlayerData> onComplete)
    {
        Bridge.storage.Get(SaveKey, (success, json) =>
        {
            if (success && !string.IsNullOrEmpty(json))
            {
                PlayerData data = JsonUtility.FromJson<PlayerData>(json) ?? new PlayerData();
                onComplete?.Invoke(data);
            }
            else
            {
                // Либо ключа ещё нет (первый запуск), либо ошибка чтения —
                // в обоих случаях безопасно стартовать с чистых данных.
                onComplete?.Invoke(new PlayerData());
            }
        });
    }
}
