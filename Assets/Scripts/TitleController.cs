using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleController : MonoBehaviour
{

    [SerializeField] private Image languageImage;
    [SerializeField]
    private List<Language> languages;
    int currentLanguageID;
    public void LoadScene()
    {
        SceneManager.LoadScene(2);
    }

    private void Start()
    {
        currentLanguageID = languages.FindIndex(x => x.languageID == SaveManager.Instance.GetLanguage());
        Debug.Log(currentLanguageID);
        languageImage.sprite = languages[currentLanguageID].languageSprite;
        AudioController.instance.PlaySound(AudioType.backgroundMusic);
    }

    public void ChangeLanguage()
    {
        currentLanguageID++;
        if(currentLanguageID > languages.Count-1)
        {
            currentLanguageID = 0;
        }
        languageImage.sprite = languages[currentLanguageID].languageSprite;
        SaveManager.Instance.ChangeLanguage(languages[currentLanguageID].languageID);
                    
    }
}

[System.Serializable]
public class Language
{
    public string languageID;
    public Sprite languageSprite;
}