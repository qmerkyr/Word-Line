using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WordBlock : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler,IEndDragHandler
{
    [SerializeField] private string word;
    public string Word{
        get { return word; }
    }
    private string themes;
    public string Themes { get  => themes; private set => themes = value; }
    [SerializeField] private TMP_Text wordText;
    
    public Action<WordBlock> OnClick;
    public Action<Vector2> OnDragging;
    public Action<WordBlock,WordBlock> OnDragged;
    public Action<string> OnStartDrag;
    [SerializeField]
    private Image backgroundImage;
    private bool isActive;
    
    private bool isHintSee;
    public bool IsHintSee { get => isHintSee; private set => isHintSee = value; }
    public bool IsActive
    {
        get { return isActive; }
        set
        {
            isActive = value;
            if (!value)
            {
                this.gameObject.SetActive(false);
            }
            else
            {
                backgroundImage.color = Color.white;
            }
        }
    }
    
    private bool isDragging;
    public bool IsDragging
    {
        get { return isDragging; }
        set
        {
            isDragging = value;
        }
    }

    private void Awake()
    {
        this.transform.localScale = Vector3.zero;
        
    }

    public void InitializeWordBlock(string value, string theme)
    {
        word = value;
        Themes = theme;
        UpdateText();
        isActive = true;
        IsDragging = false;
        this.transform.DOScale(new Vector3(1,1,1), 0.5f).SetEase(Ease.OutBack);
        
    }
    public void InitializeWordBlock(string value, string theme, bool isHint)
    {
        word = value;
        Themes = theme;
        UpdateText();
        isActive = true;
        IsHintSee = isHint;
        if (!IsHintSee)
        {
            backgroundImage.color = Color.white;
        }
        else
        {
            backgroundImage.color = Color.green;
        }
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (IsDragging) return;
        
        if (isActive)
        {
            OnClick?.Invoke(this);
        }
    }
    public void UpdateText()
    {
        wordText.text = word;
    }

    public void SetHintColor()
    {
        isHintSee = true;
        backgroundImage.color = Color.green;
        Sequence sequence = DOTween.Sequence();
        sequence.Append(transform.DOScale(new Vector3(1.1f,1.1f,1.1f), 0.5f).SetEase(Ease.OutBack));
        sequence.Append(transform.DOScale(new Vector3(1f,1f,1f), 0.5f).SetEase(Ease.OutBack));
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (GameManager.Instance.GetIsMove()) return;
        
        backgroundImage.gameObject.SetActive(false);
        IsDragging = true;
        OnStartDrag?.Invoke(word);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (GameManager.Instance.GetIsMove() && !IsDragging) return;
        var canvas = GetComponentInParent<Canvas>().rootCanvas;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.GetComponent<RectTransform>(), // корневой Canvas
            eventData.position,                   // позиция мыши
            eventData.pressEventCamera,           // камера
            out Vector2 localPoint                // результат
        );
        
        OnDragging?.Invoke(localPoint);
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        if (GameManager.Instance.GetIsMove() && !IsDragging) return;
        List<RaycastResult> result = new();
        
        result.Clear(); 
        EventSystem.current.RaycastAll(eventData, result);
        WordBlock secondBlock = null;
        foreach (var r in result)
        {
            secondBlock = r.gameObject.GetComponent<WordBlock>();
            if (secondBlock != null)
            {
                break;
            }
        }
        OnDragged?.Invoke(this, secondBlock);
        if(secondBlock == null)
            backgroundImage.gameObject.SetActive(true);
        
        IsDragging = false;
    }

    public void SetBackroundImage(bool value)
    {
        backgroundImage.gameObject.SetActive(value);
    }

    public Vector2 GetWordPosition()
    {
        var canvas = GetComponentInParent<Canvas>().rootCanvas;
        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(Camera.main, backgroundImage.gameObject.transform.position);
        
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.GetComponent<RectTransform>(),
            screenPoint,
            Camera.main,
            out Vector2 wordPosition
        );
        return wordPosition;
    }
}