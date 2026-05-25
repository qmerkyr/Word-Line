using System;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;


    [SerializeField] private PlayerData currentData;

    private ISaveSystem saveSystem;
    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        LoadSave();
    }

    private void LoadSave()
    {
        #if UNITY_WEBGL
        
        #else
        saveSystem = new PlayerPrefsSave();
#endif

        currentData = saveSystem.LoadData();
        if (currentData == null)
        {
            currentData = new PlayerData();
        }

        if (string.IsNullOrEmpty(currentData.language))
        {
            currentData.language = GetSystemLanguage();
        }
        saveSystem.SaveData(currentData);
    }

    public string GetSystemLanguage()
    {
        switch (Application.systemLanguage)
        {
            case SystemLanguage.Russian:
                return "RU";
            case SystemLanguage.Ukrainian:
                return "UA";
            default:
                return "EN";
        }
    }
    public int GetLevel() => currentData.level;

    public void CompleteLevel()
    {
        currentData.level++;
        saveSystem.SaveData(currentData);
    }
}
