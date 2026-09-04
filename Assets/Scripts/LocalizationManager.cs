using System;
using System.Collections.Generic;
using UnityEngine;

public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager Instance;

    // Подписывайся на это, если тексту нужно обновиться при смене языка
    public static event Action OnLanguageChanged;
    public bool IsLoaded { get; private set; }

    private Dictionary<string, string> currentStrings = new();
    private const string FallbackLanguage = "en";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (SaveManager.Instance != null && SaveManager.Instance.IsDataLoaded)
        {
            LoadLanguage(SaveManager.Instance.GetLanguage());
        }
        else
        {
            SaveManager.OnDataLoaded += HandleSaveDataLoaded;
        }
    }

    private void OnDestroy()
    {
        SaveManager.OnDataLoaded -= HandleSaveDataLoaded;
    }

    private void HandleSaveDataLoaded()
    {
        SaveManager.OnDataLoaded -= HandleSaveDataLoaded;
        LoadLanguage(SaveManager.Instance.GetLanguage());
    }

    public void LoadLanguage(string languageCode)
    {
        TextAsset json = Resources.Load<TextAsset>($"Localization/{languageCode}");

        if (json == null)
        {
            Debug.LogWarning($"Нет файла локализации для '{languageCode}', fallback на '{FallbackLanguage}'");
            json = Resources.Load<TextAsset>($"Localization/{FallbackLanguage}");
        }

        currentStrings.Clear();

        if (json != null)
        {
            // JsonUtility не парсит массив как корневой элемент — оборачиваем
            string wrapped = "{\"items\":" + json.text + "}";
            EntryListWrapper wrapper = JsonUtility.FromJson<EntryListWrapper>(wrapped);

            foreach (var entry in wrapper.items)
            {
                currentStrings[entry.key] = entry.value;
            }
        }
        else
        {
            Debug.LogError("Не найден ни один файл локализации, даже fallback!");
        }

        IsLoaded = true;
        OnLanguageChanged?.Invoke();
    }

    // Для простого статичного текста
    public string Get(string key)
    {
        if (currentStrings.TryGetValue(key, out string value))
        {
            return value;
        }
        Debug.LogWarning($"Localization key not found: '{key}'");
        return key; // виден сам ключ вместо текста — сразу заметно, что перевод не найден
    }

    // Для текста с параметрами, например "Level {0}" / "{0}/{1}"
    public string GetFormatted(string key, params object[] args)
    {
        string template = Get(key);
        try
        {
            return string.Format(template, args);
        }
        catch (FormatException)
        {
            Debug.LogWarning($"Некорректный формат в ключе '{key}': '{template}'");
            return template;
        }
    }

    [Serializable]
    private class LocalizationEntry
    {
        public string key;
        public string value;
    }

    [Serializable]
    private class EntryListWrapper
    {
        public LocalizationEntry[] items;
    }
}