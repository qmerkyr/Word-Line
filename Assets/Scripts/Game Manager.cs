using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private string language;
    
    [SerializeField] private List<Themes> allThemes;
    
    [SerializeField] private List<Themes> currentThemes;
    [SerializeField] private int countThemes;
    private List<KeyValuePair<string, string>> gameWord = new List<KeyValuePair<string, string>>();

    [SerializeField] private GameObject wordBlockPrefab;
    [SerializeField] private List<Transform> lineTransforms = new List<Transform>();
    [SerializeField] private List<LineComplete> lineAnimations = new List<LineComplete>();
    [SerializeField] private List<Color> lineColors = new List<Color>();
    [SerializeField] private Button helpButton;
    [SerializeField] private RectTransform moveObject;
    [SerializeField] private TMP_Text wordMoveText;
    
    [SerializeField] private TMP_Text lineCompleteText;
    private List<WordBlock> allBlocks = new List<WordBlock>();
    private List<int> linesCompleted = new List<int>();
    private List<WordBlock> wordToSwap = new List<WordBlock>();
    
    
    private void Awake()
    {
        LoadThemes();
        moveObject.gameObject.SetActive(false);
        lineCompleteText.text = $"{SaveManager.Instance.GetLevel()}/{countThemes}";
    }
    private void LoadThemes()
    {
        allThemes.AddRange(Resources.LoadAll<Themes>($"Themes/{language}"));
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
        SelectedThemes();
        helpButton.onClick.AddListener(UseHelp);
    }

    private void SelectedThemes()
    {
        if (allThemes.Count > 0)
        {
            currentThemes.Clear();
            MoveRandomThemes(allThemes, countThemes);
            AddWordOnPlay();
            CreateBlocks();
            InitializeBlock();
        }
        
    }

    private void MoveRandomThemes(List<Themes> fromList, int count)
    {
        int countToMove = Mathf.Min(count, fromList.Count);

        for (int i = 0; i < countToMove; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, fromList.Count);
            currentThemes.Add(fromList[randomIndex]);
            fromList.RemoveAt(randomIndex);
        }

        
    }

    private void AddWordOnPlay()
    {
        foreach (var item in currentThemes)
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
        foreach (var item in gameWord)
        {
            Debug.Log("Word "  + item.Key + " Themes " + item.Value);
        }
    }

    private void CreateBlocks()
    {
        GameObject createdBlock;
        for (int i = 0; i < lineTransforms.Count; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                createdBlock = Instantiate(wordBlockPrefab, lineTransforms[i],false);
                allBlocks.Add(createdBlock.GetComponent<WordBlock>());
            }
        }
    }

    private void InitializeBlock()
    {
        for (int i = 0; i < allBlocks.Count && i < gameWord.Count; i++)
        {
            int index = i;
            DOVirtual.DelayedCall((0.2f + (index * 0.1f)), () => {
                allBlocks[index].InitializeWordBlock(gameWord[index].Key,  gameWord[index].Value);
                allBlocks[index].OnClick += SwapBlockOnClick;
                allBlocks[index].OnDragging +=  MoveObject;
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
                lineCompleteText.text = $"{linesCompleted.Count}/{countThemes}";
                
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
        
        if (lineTransforms.Count == linesCompleted.Count)
        {
            Debug.Log("Complete Level");
            SaveManager.Instance.CompleteLevel();
        }
    }
    public void SwapBlockOnClick(WordBlock value)
    {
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
            
            moveObject.DOAnchorPos(first.GetWordPosition(), 1f)
                .SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    moveObject.gameObject.SetActive(false);
                    first.SetBackroundImage(true);
                });
            EnableMoveObject(first.Word);
            
            CheckCompleteLine();
    }
    private void UseHelp()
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

    private void MoveObject(Vector2 position)
    {
        moveObject.anchoredPosition =  position;
    }
    private void DisableMoveObject(WordBlock  first, WordBlock  second)
    {
        moveObject.gameObject.SetActive(false);
        if (first != null)
        {
            Debug.Log(first.Themes);
        }

        if (second != null)
        {
            Debug.Log(second.Themes);
        }
        if (first != null && second != null)
        {
            SwapBlockOnDrag(first, second);
            
        }
    }

    private void EnableMoveObject(string word)
    {
        moveObject.gameObject.SetActive(true);
        wordMoveText.text = word;
    }
}
