using UnityEngine;

public class PlayerPrefsSave : ISaveSystem
{
    public void  SaveData(PlayerData data)
    {
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString("saveWord", json);
        
    }

    public PlayerData LoadData()
    {
        string json = PlayerPrefs.GetString("saveWord");
        PlayerData myClass = JsonUtility.FromJson<PlayerData>(json);
        if (myClass == null)
        {
            myClass = new PlayerData();
        }
        
        return myClass;
    }
}
