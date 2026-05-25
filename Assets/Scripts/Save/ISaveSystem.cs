using UnityEngine;

public interface ISaveSystem
{
    public abstract void SaveData( PlayerData data);
    public abstract PlayerData LoadData();
}
