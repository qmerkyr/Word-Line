using System;
using UnityEngine;

public interface ISaveSystem
{
    void SaveData(PlayerData data, Action<bool> onComplete = null);
    void LoadData(Action<PlayerData> onComplete);
}
