using UnityEngine;

using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Кладём в папку Editor — иначе Unity попытается собрать этот код в билд
// и упадёт, т.к. UnityEditor доступен только внутри редактора.
public static class LevelDataFactory
{
    // Поменяй путь под свою структуру папок, если Levels лежат не в Resources
    private const string LevelsFolder = "Assets/Resources/Levels/ru";

    [MenuItem("Assets/Create/Scriptable Objects/LevelData (Auto ID)")]
    public static void CreateLevelDataWithAutoId()
    {
        if (!Directory.Exists(LevelsFolder))
        {
            Directory.CreateDirectory(LevelsFolder);
        }

        int nextId = GetNextLevelId();

        LevelData asset = ScriptableObject.CreateInstance<LevelData>();
        asset.SetLevelID(nextId);

        string assetPath = AssetDatabase.GenerateUniqueAssetPath(
            $"{LevelsFolder}/Level_{nextId}.asset");

        AssetDatabase.CreateAsset(asset, assetPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // Сразу выделяем созданный ассет в Project-окне для удобства
        Selection.activeObject = asset;
        EditorGUIUtility.PingObject(asset);
    }

    private static int GetNextLevelId()
    {
        string[] guids = AssetDatabase.FindAssets("t:LevelData", new[] { LevelsFolder });

        if (guids.Length == 0)
        {
            return 1;
        }

        int maxId = guids
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(AssetDatabase.LoadAssetAtPath<LevelData>)
            .Where(level => level != null)
            .Select(level => level.levelID)
            .DefaultIfEmpty(0)
            .Max();

        return maxId + 1;
    }
}
