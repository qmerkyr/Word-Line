using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;
    
    public static event Action OnDataLoaded;
    public static event Action<bool> OnChangeSound;
    public bool IsDataLoaded { get; private set; }
 
    [SerializeField] private PlayerData currentData;
 
    private ISaveSystem saveSystem;
 
    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
 
    private void Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        saveSystem = new WebGLSave();
#else
        saveSystem = new PlayerPrefsSave();
#endif
        LoadSave();
    }
 
    private void LoadSave()
    {
        saveSystem.LoadData(loadedData =>
        {
            currentData = loadedData ?? new PlayerData();
 
            if (string.IsNullOrEmpty(currentData.language))
            {
                currentData.language = GetSystemLanguage();
            }
 
            saveSystem.SaveData(currentData);
 
            IsDataLoaded = true;
            OnDataLoaded?.Invoke();
            DontDestroyOnLoad(this);
            SceneManager.LoadScene(1);
        });
    }
 
    public string GetSystemLanguage()
    {
        switch (Application.systemLanguage)
        {
            case SystemLanguage.Russian:
                return "ru";
            case SystemLanguage.Dutch:
                return "du";
            case SystemLanguage.Ukrainian:
                return "uk";
            case SystemLanguage.French:
                return "fr";
            default:
                return "en";
        }
    }
 
    public void ChangeLanguage(string language)
    {
        currentData.language = language;
        saveSystem.SaveData(currentData);
        LocalizationManager.Instance.LoadLanguage(language);
    }
 
    public int GetLevel() => currentData.level;
    public string GetLanguage() => currentData.language;
    public bool GetSound() => currentData.isSound;
 
    public void CompleteLevel()
    {
        currentData.level++;
        saveSystem.SaveData(currentData);
    }

    public void RestartGame()
    {
        currentData.level = 1;
        saveSystem.SaveData(currentData);
    }

    public void ChangeSound()
    {
        currentData.isSound = !currentData.isSound;
        saveSystem.SaveData(currentData);
        OnChangeSound?.Invoke(currentData.isSound);
    }
}
