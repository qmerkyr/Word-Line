using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Playgama;
using Playgama.Modules.Advertisement;
using Playgama.Modules.Platform;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    
    public static GameManager Instance;
    [SerializeField] private int countThemes;
    private List<KeyValuePair<string, string>> gameWord = new List<KeyValuePair<string, string>>();

    [SerializeField] private GameObject wordBlockPrefab;
    [SerializeField] private List<Transform> lineTransforms = new List<Transform>();
    [SerializeField] private List<LineComplete> lineAnimations = new List<LineComplete>();
    [SerializeField] private List<Color> lineColors = new List<Color>();
    [SerializeField] private Button helpButton;
    [SerializeField] private RectTransform moveObject;
    [SerializeField] private TMP_Text wordMoveText;
    [SerializeField] private TMP_Text levelIDText;
    [SerializeField] private TMP_Text lineCompleteText;

    [Header("End states")]
    [SerializeField] private GameObject noMoreLevelsPanel; // "Ты прошёл все уровни!"
    [SerializeField] private float delayBeforeNextLevel = 1.5f;
    [SerializeField] private FinishWindow  finishWindow;
    [SerializeField] private Button restartButton;
    private List<WordBlock> allBlocks = new List<WordBlock>();
    private List<int> linesCompleted = new List<int>();
    private List<WordBlock> wordToSwap = new List<WordBlock>();

    private Dictionary<int, LevelData> levelsById = new();
    private int currentLevel;
    public bool GetIsMove()=>isMove;
    private bool isMove = false;
    
    private static bool hasSentGameReady = false;

    private void Awake()
    {
        Instance = this;
        LoadLevels();
    }

    private void LoadLevels()
    {
        // Подключаем ДО всех ранних return — иначе кнопка не сработает
        // на экране "уровни закончились" и в других краевых случаях
        restartButton.onClick.AddListener(RestartGame);

        for (int i = lineColors.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (lineColors[i], lineColors[j]) = (lineColors[j], lineColors[i]);
        }
        LevelData[] loaded = Resources.LoadAll<LevelData>($"Levels/{SaveManager.Instance.GetLanguage()}");
        levelsById = loaded.ToDictionary(l => l.levelID, l => l);

        if (lineTransforms.Count != countThemes)
        {
            Debug.LogError("There are " + lineTransforms.Count + " themes in theme list.");
            return;
        }
        if (lineAnimations.Count != lineTransforms.Count)
        {
            Debug.LogError("lineTransforms not equal lineAnimations");
            return;
        }
        if (lineColors.Count != lineAnimations.Count)
        {
            Debug.LogError("lineColors not equal lineAnimations");
            return;
        }

        currentLevel = SaveManager.Instance.GetLevel();
        levelIDText.text = LocalizationManager.Instance.GetFormatted("level_label", currentLevel);
        
        if (!levelsById.TryGetValue(currentLevel, out LevelData currentLevelData))
        {
            ShowNoMoreLevels();
            return;
        }

        if (currentLevelData.themeGroup.Count != countThemes)
        {
            Debug.LogError($"Level {currentLevel} has {currentLevelData.themeGroup.Count} theme groups, expected {countThemes}");
            return;
        }

        moveObject.gameObject.SetActive(false);
        lineCompleteText.text = LocalizationManager.Instance.GetFormatted("progress_label", 0, countThemes);

        AddWordOnPlay(currentLevelData);
        CreateBlocks();
        InitializeBlock();
        helpButton.onClick.AddListener(UseHelp);

        if (!hasSentGameReady)
        {
            hasSentGameReady = true;
            // Игра реально готова к показу: первый уровень собран, игрок
            // может взаимодействовать. Обязательный сигнал платформе —
            // без него портал держит свой лоадер поверх игры бесконечно.
            Bridge.platform.SendMessage(PlatformMessage.GameReady);
        }
    }

    private void RestartGame()
    {
        SaveManager.Instance.RestartGame();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    private void ShowNoMoreLevels()
    {
        Debug.Log("No more levels available");
        if (noMoreLevelsPanel != null)
        {
            noMoreLevelsPanel.SetActive(true);
        }
    }

    private void AddWordOnPlay(LevelData currentLevelData)
    {
        foreach (var item in currentLevelData.themeGroup)
        {
            for (int i = 0; i < item.words.Count; i++)
            {
                gameWord.Add(new KeyValuePair<string, string>(item.words[i], item.themeName));
            }
        }
        for (int i = gameWord.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (gameWord[i], gameWord[j]) = (gameWord[j], gameWord[i]);
        }
    }

    private void CreateBlocks()
    {
        GameObject createdBlock;
        for (int i = 0; i < lineTransforms.Count; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                createdBlock = Instantiate(wordBlockPrefab, lineTransforms[i], false);
                allBlocks.Add(createdBlock.GetComponent<WordBlock>());
            }
        }
    }

    private void InitializeBlock()
    {
        for (int i = 0; i < allBlocks.Count && i < gameWord.Count; i++)
        {
            int index = i;
            DOVirtual.DelayedCall((0.2f + (index * 0.1f)), () =>
            {
                allBlocks[index].InitializeWordBlock(gameWord[index].Key, gameWord[index].Value);
                allBlocks[index].OnClick += SwapBlockOnClick;
                allBlocks[index].OnDragging += MoveObject;
                allBlocks[index].OnDragged += DisableMoveObject;
                allBlocks[index].OnStartDrag += EnableMoveObject;
            });
        }
    }

    private void CheckCompleteLine()
    {
        WordBlock[] lineBlocks;
        for (int i = 0; i < lineTransforms.Count; i++)
        {
            if (linesCompleted.Contains(i))
            {
                continue;
            }
            lineBlocks = lineTransforms[i].GetComponentsInChildren<WordBlock>(true);
            if (lineBlocks.Select(x => x.Themes).Distinct().Count() == 1)
            {
                linesCompleted.Add(i);
                FinishLine(lineBlocks, i);
                lineCompleteText.text = LocalizationManager.Instance.GetFormatted("progress_label", linesCompleted.Count, countThemes);
                AudioController.instance.PlaySound(AudioType.lineComplated);
            }
        }
    }

    private void FinishLine(WordBlock[] line, int lineIndex)
    {
        string theme = line[0].Themes;
        string word = string.Join(", ", line.Select(x => x.Word));
        foreach (var item in line)
        {
            item.IsActive = false;
        }
        lineAnimations[lineIndex].PlayAnimationLineComplete(theme, word, lineColors[lineIndex]);

        CheckCompleteLevel();
    }

    private void CheckCompleteLevel()
    {
        if (lineTransforms.Count != linesCompleted.Count)
        {
            return;
        }

        Debug.Log("Complete Level");
        SaveManager.Instance.CompleteLevel();

        // Небольшая пауза, чтобы игрок увидел анимацию последней завершённой линии,
        // затем перезагружаем сцену — это чисто и просто сбрасывает всё состояние
        // (gameWord/allBlocks/linesCompleted) и подхватывает следующий уровень
        // через новый Awake(). Если уровней больше нет — LoadLevels() сам покажет noMoreLevelsPanel.
        DOVirtual.DelayedCall(delayBeforeNextLevel, () =>
        {
            finishWindow.PlayAnimations();
        });
    }

    public void SwapBlockOnClick(WordBlock value)
    {
        if(isMove) return;
        wordToSwap.Add(value);
        if (wordToSwap.Count == 2)
        {
            string tempTheme = wordToSwap[0].Themes;
            string tempWord = wordToSwap[0].Word;
            bool tempHint = wordToSwap[0].IsHintSee;
            wordToSwap[0].InitializeWordBlock(wordToSwap[1].Word, wordToSwap[1].Themes, wordToSwap[1].IsHintSee);
            wordToSwap[1].InitializeWordBlock(tempWord, tempTheme, tempHint);

            wordToSwap.Clear();
            CheckCompleteLine();
        }
    }

    public void SwapBlockOnDrag(WordBlock first, WordBlock second)
    {
        string tempTheme = first.Themes;
        string tempWord = first.Word;
        bool tempHint = first.IsHintSee;
        first.InitializeWordBlock(second.Word, second.Themes, second.IsHintSee);
        second.InitializeWordBlock(tempWord, tempTheme, tempHint);

        second.SetBackroundImage(true);
        moveObject.anchoredPosition = second.GetWordPosition();
        EnableMoveObject(first.Word);
        isMove = true;
        moveObject.DOAnchorPos(first.GetWordPosition(), 1f)
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                moveObject.gameObject.SetActive(false);
                first.SetBackroundImage(true);
                isMove = false;
                wordToSwap.Clear();
                CheckCompleteLine();
            });
        
    }

    [SerializeField] private string hintAdPlacement = "hint";

    private void UseHelp()
    {
        helpButton.interactable = false;
        Bridge.advertisement.rewardedStateChanged += OnHintRewardedStateChanged;
        Bridge.advertisement.ShowRewarded(hintAdPlacement);
    }

    private void OnHintRewardedStateChanged(RewardedState state)
    {
        Debug.Log($"[Rewarded] state = {state}"); // временный лог для диагностики порядка событий

        switch (state)
        {
            case RewardedState.Rewarded:
                Bridge.advertisement.rewardedStateChanged -= OnHintRewardedStateChanged;
                RevealHint();
                break;

            case RewardedState.Closed:
            case RewardedState.Failed:
                Bridge.advertisement.rewardedStateChanged -= OnHintRewardedStateChanged;
                helpButton.interactable = true;
                break;

            // Loading / Opened / любое другое состояние — намеренно не даём
            // награду и не трогаем кнопку, просто ждём
            default:
                break;
        }
    }

    private void RevealHint()
    {
        var findForThemes = allBlocks
            .Where(x => x.IsActive)
            .GroupBy(x => x.Themes)
            .OrderBy(x => UnityEngine.Random.value)
            .FirstOrDefault();

        if (findForThemes == null)
        {
            Debug.LogError("No 4 themes found");
            return;
        }

        foreach (var item in findForThemes)
        {
            item.SetHintColor();
        }

        helpButton.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        try
        {
            Bridge.advertisement.rewardedStateChanged -= OnHintRewardedStateChanged;
        }
        catch (System.NullReferenceException)
        {
            
        }
    }

    private void MoveObject(Vector2 position)
    {
        moveObject.anchoredPosition = position;
    }

    private void DisableMoveObject(WordBlock first, WordBlock second)
    {
        moveObject.gameObject.SetActive(false);

        if (first != null && second != null && !isMove)
        {   
            SwapBlockOnDrag(first, second);
        }
    }

    private void EnableMoveObject(string word)
    {
        if (isMove) return;
        moveObject.gameObject.SetActive(true);
        wordMoveText.text = word;
    }
}