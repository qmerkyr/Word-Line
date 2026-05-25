using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class ThemesImporter : EditorWindow
{
    private string jsonInput = "";
    private string savePath = "Assets/Resources/Themes";
    private string language = "ru";
    private Vector2 scroll;

    [MenuItem("Tools/Themes Importer")]
    public static void OpenWindow()
    {
        GetWindow<ThemesImporter>("Themes Importer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Themes JSON Importer", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        language = EditorGUILayout.TextField("Language", language);
        savePath = EditorGUILayout.TextField("Save Path", savePath);

        EditorGUILayout.Space();
        GUILayout.Label("JSON:");

        scroll = EditorGUILayout.BeginScrollView(scroll, GUILayout.Height(300));
        jsonInput = EditorGUILayout.TextArea(jsonInput, GUILayout.ExpandHeight(true));
        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space();

        if (GUILayout.Button("Import", GUILayout.Height(40)))
        {
            Import();
        }
    }

    private void Import()
    {
        if (string.IsNullOrEmpty(jsonInput))
        {
            EditorUtility.DisplayDialog("Error", "JSON is empty!", "OK");
            return;
        }

        string wrappedJson = "{\"themes\":" + jsonInput + "}";
        ThemeListWrapper wrapper = JsonUtility.FromJson<ThemeListWrapper>(wrappedJson);

        if (wrapper == null || wrapper.themes == null || wrapper.themes.Count == 0)
        {
            EditorUtility.DisplayDialog("Error", "Failed to parse JSON!", "OK");
            return;
        }

        string fullPath = $"{savePath}/{language}";

        if (!AssetDatabase.IsValidFolder(savePath))
            AssetDatabase.CreateFolder("Assets/Resources", "Themes");

        if (!AssetDatabase.IsValidFolder(fullPath))
            AssetDatabase.CreateFolder(savePath, language);

        int created = 0;
        foreach (var data in wrapper.themes)
        {
            Themes asset = ScriptableObject.CreateInstance<Themes>();
            asset.themeName = data.themeName;
            asset.words = data.words;

            string assetPath = $"{fullPath}/{data.themeName}.asset";
            AssetDatabase.CreateAsset(asset, assetPath);
            created++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Success", $"Created {created} themes in {fullPath}", "OK");
    }

    [System.Serializable]
    private class ThemeListWrapper
    {
        public List<ThemeData> themes;
    }

    [System.Serializable]
    private class ThemeData
    {
        public string themeName;
        public List<string> words;
    }
}