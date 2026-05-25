using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LineComplete : MonoBehaviour
{
    
    [SerializeField]
    private TMP_Text themeText;
    [SerializeField]
    private TMP_Text wordsText;

    [SerializeField] private Image backgroundImage;
    
    private float width;
    
    [SerializeField]
    private float animationDuration = 0.3f;
    private void Awake()
    {
        themeText.alpha = 0f;
        wordsText.alpha = 0f;
    }

    private void Start()
    {
        width = backgroundImage.rectTransform.rect.width;
        backgroundImage.rectTransform.sizeDelta = new Vector2(0, backgroundImage.rectTransform.sizeDelta.y);
    }

    public void PlayAnimationLineComplete(string theme, string words, Color color)
    {
        backgroundImage.color = color;
        backgroundImage.rectTransform.DOSizeDelta(new Vector2(width, backgroundImage.rectTransform.sizeDelta.y), animationDuration).SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                themeText.text = theme;
                wordsText.text = words;
                
                themeText.DOFade(1f, animationDuration);
                wordsText.DOFade(1f, animationDuration);
                
            }); 
    }
}
