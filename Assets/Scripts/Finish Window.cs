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

    [Header("Interstitial ads")]
    [Tooltip("Реклама перед каждым N-м уровнем (3 → перед 3, 6, 9...). 0 — выключить.")]
    [SerializeField] private int adEveryNLevels = 3;
    [SerializeField] private string interstitialPlacement = "level_start";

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
        // Защита от двойного нажатия, пока грузится реклама
        nextButton.interactable = false;

        // SaveManager.CompleteLevel() уже вызван в GameManager.CheckCompleteLevel(),
        // поэтому здесь GetLevel() возвращает номер СЛЕДУЮЩЕГО уровня
        int nextLevel = SaveManager.Instance.GetLevel();

        if (adEveryNLevels > 0 && nextLevel % adEveryNLevels == 0)
        {
            InterstitialAd.Show(interstitialPlacement, LoadNextLevel);
        }
        else
        {
            LoadNextLevel();
        }
    }

    private void LoadNextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}