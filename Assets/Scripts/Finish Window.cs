using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FinishWindow : MonoBehaviour
{
    [SerializeField] private Image darkImage;
    [SerializeField] private Image trophyImage;
    [SerializeField] private TMP_Text trophyText;
    [SerializeField] private Button nextButton;

    private void Awake()
    {
        darkImage.color = new Color32(0, 0, 0, 0);
        trophyImage.transform.localScale = new Vector3(0, 0, 0);
        trophyText.transform.localScale = new Vector3(0, 0, 0);
        nextButton.transform.localScale = new Vector3(0, 0, 0);
        
        nextButton.onClick.AddListener(NextLevel);
    }

    public void PlayAnimations()
    {
        AudioController.instance.PlaySound(AudioType.winRound);
        this.gameObject.SetActive(true);
        nextButton.interactable = false;
        Sequence sequence = DOTween.Sequence();
        sequence.Append(darkImage.DOFade(0.95f, 0.3f));
        sequence.AppendInterval(0.3f);
        sequence.Append(trophyImage.transform.DOScale(1, 0.4f));
        sequence.Join(trophyText.transform.DOScale(1, 0.4f));
        sequence.AppendInterval(0.3f);
        sequence.Append(nextButton.transform.DOScale(1, 0.3f));
        sequence.OnComplete(() =>
            {
                nextButton.interactable = true;
            }
        );
    }

    private void NextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
