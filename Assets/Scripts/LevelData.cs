using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/LevelData")]
public class LevelData : ScriptableObject
{
    public int levelID;
    public List<ThemeData> themeGroup; 
#if UNITY_EDITOR
    // Позволяет фабрике (см. LevelDataFactory) проставить ID при создании ассета
    public void SetLevelID(int id) => levelID = id;
#endif
}
[System.Serializable]
public class ThemeData
{
    public string themeName;
    public List<string> words;
    public Sprite themeIcon;
}
