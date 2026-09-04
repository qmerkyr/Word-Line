using System;
using UnityEngine;
using UnityEngine.UI;

public class SoundButton : MonoBehaviour
{
    [SerializeField] private Image buttonImage;
    [SerializeField] private Sprite onSprite;
    [SerializeField] private Sprite offSprite;

    private void Start()
    {
        ChangeImage(SaveManager.Instance.GetSound());
        SaveManager.OnChangeSound += ChangeImage;
    }

    public void OnClick()
    {
        SaveManager.Instance.ChangeSound();
    }

    public void ChangeImage(bool value)
    {
        buttonImage.sprite = value ? onSprite : offSprite;
    }

    private void OnDisable()
    {
        SaveManager.OnChangeSound -= ChangeImage;
    }
}
