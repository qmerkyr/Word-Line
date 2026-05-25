using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Themes", menuName = "Scriptable Objects/Themes")]
public class Themes : ScriptableObject
{
    public string themeName;
    public List<string> words;
    public List<string> idealThemes;
}
