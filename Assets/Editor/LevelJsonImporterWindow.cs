using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Editor-only инструмент — держим в папке Editor.
public class LevelJsonImporterWindow : EditorWindow
{
    private TextAsset jsonFile;
    private string language = "RU";
    private const string LevelsRootFolder = "Assets/Resources/Levels";

    [MenuItem("Tools/Word Connections/Import Levels From JSON")]
    public static void ShowWindow()
    {
        GetWindow<LevelJsonImporterWindow>("Import Levels");
    }

    private void OnGUI()
    {
        GUILayout.Label("Импорт уровней из JSON", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        jsonFile = (TextAsset)EditorGUILayout.ObjectField("JSON файл", jsonFile, typeof(TextAsset), false);
        language = EditorGUILayout.TextField("Язык (папка, напр. RU)", language);

        EditorGUILayout.Space();
        EditorGUILayout.HelpBox(
            "JSON файл должен лежать где-то в Assets (например, Assets/LevelSource/levels_easy.json), " +
            "чтобы Unity увидел его как TextAsset.",
            MessageType.Info);

        EditorGUILayout.Space();

        using (new EditorGUI.DisabledScope(jsonFile == null || string.IsNullOrWhiteSpace(language)))
        {
            if (GUILayout.Button("Импортировать", GUILayout.Height(30)))
            {
                ImportLevels(jsonFile.text, language.Trim());
            }
        }
    }

    private void ImportLevels(string json, string lang)
    {
        LevelJson[] levels;
        try
        {
            // JsonUtility не умеет парсить массив как корневой элемент напрямую —
            // оборачиваем в объект-обёртку.
            string wrapped = "{\"items\":" + json + "}";
            levels = JsonUtility.FromJson<LevelListWrapper>(wrapped).items;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Не удалось распарсить JSON: {e.Message}");
            return;
        }

        if (levels == null || levels.Length == 0)
        {
            Debug.LogWarning("Файл пустой или не содержит уровней.");
            return;
        }

        string folder = $"{LevelsRootFolder}/{lang}";
        if (!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }

        int created = 0, updated = 0, warnings = 0;

        foreach (var levelJson in levels)
        {
            if (!ValidateLevel(levelJson, out string error))
            {
                Debug.LogWarning($"Level {levelJson.levelID}: {error} — импортирован как есть, проверь вручную.");
                warnings++;
            }

            string assetPath = $"{folder}/Level_{levelJson.levelID}.asset";
            LevelData asset = AssetDatabase.LoadAssetAtPath<LevelData>(assetPath);
            bool isNew = asset == null;

            if (isNew)
            {
                asset = ScriptableObject.CreateInstance<LevelData>();
            }

            asset.SetLevelID(levelJson.levelID);
            asset.themeGroup = levelJson.themeGroup.Select(t => new ThemeData
            {
                themeName = t.themeName,
                words = t.words.ToList(),
                themeIcon = isNew ? null : asset.themeGroup?
                    .FirstOrDefault(existing => existing.themeName == t.themeName)?.themeIcon
            }).ToList();

            if (isNew)
            {
                AssetDatabase.CreateAsset(asset, assetPath);
                created++;
            }
            else
            {
                EditorUtility.SetDirty(asset);
                updated++;
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"Импорт завершён. Создано: {created}, обновлено: {updated}, предупреждений: {warnings}.");
    }

    // Ловим самые частые проблемы контента до того, как они станут багом в игре
    private bool ValidateLevel(LevelJson level, out string error)
    {
        if (level.themeGroup == null || level.themeGroup.Length != 5)
        {
            error = $"ожидалось 5 тем, найдено {level.themeGroup?.Length ?? 0}";
            return false;
        }

        var allWords = new System.Collections.Generic.List<string>();
        foreach (var theme in level.themeGroup)
        {
            if (theme.words == null || theme.words.Length != 4)
            {
                error = $"тема '{theme.themeName}' должна содержать ровно 4 слова";
                return false;
            }
            allWords.AddRange(theme.words.Select(w => w.Trim().ToLowerInvariant()));
        }

        if (allWords.Distinct().Count() != allWords.Count)
        {
            error = "внутри уровня есть повторяющиеся слова между темами";
            return false;
        }

        error = null;
        return true;
    }

    [System.Serializable]
    private class LevelListWrapper
    {
        public LevelJson[] items;
    }

    [System.Serializable]
    private class LevelJson
    {
        public int levelID;
        public ThemeGroupJson[] themeGroup;
    }

    [System.Serializable]
    private class ThemeGroupJson
    {
        public string themeName;
        public string[] words;
    }
}