using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPage : Page
{
    [SerializeField] private Button playButton;
    [SerializeField] private TMP_Text feeText;

    [SerializeField] private Button profileButton;

    [SerializeField] private Button bombCollectionButton;
    [SerializeField] private Button cannonCollectionButton;

    [SerializeField] private StageSO activeStage;
    private int stageIndex = 0;
    private int levelIndex = 0;
    private int subLevelIndex = 0;

    [SerializeField] private TMP_Text stageNameText;
    [SerializeField] private TMP_Text stageNumberText;
    [SerializeField] private GameObject stageLock;
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;

    [SerializeField] private Button dailyLoginButton;

    protected override void Start()
    {
        base.Start();

        playButton.onClick.AddListener(() => { PlayGame(); });
        profileButton.onClick.AddListener(() => GameManager.Instance.ShowWidget(WidgetName.Profile, null));
        dailyLoginButton.onClick.AddListener(() => GameManager.Instance.ShowWidget(WidgetName.DailyReward, null));

        bombCollectionButton.onClick.AddListener(() => GameManager.Instance.ShowWidget(WidgetName.BombCollection, null));
        cannonCollectionButton.onClick.AddListener(() => GameManager.Instance.ShowWidget(WidgetName.CannonCollection, null));

        leftButton.onClick.AddListener(() => ChangeStage(false));
        rightButton.onClick.AddListener(() => ChangeStage(true));

        SetupStage();
    }

    private void ChangeStage(bool isRight)
    {
        if (isRight) 
        {
            subLevelIndex++;
            if (subLevelIndex >= activeStage.allLevels[levelIndex].waveDatas.Length) 
            {
                levelIndex++;
                subLevelIndex = 0;

                if (levelIndex >= activeStage.allLevels.Length)
                {
                    stageIndex++;
                    levelIndex = 0;
                    subLevelIndex = 0;

                    if (stageIndex >= 3)
                    {
                        stageIndex = 0;
                        levelIndex = 0;
                        subLevelIndex = 0;
                    }
                }
            }
        }
        else
        {
            subLevelIndex--;
            if(stageIndex < 0) { return; }
        }

        SetupStage();
    }

    private void SetupStage()
    {
        activeStage = GameManager.Instance.GetStageByIndex(stageIndex);
        stageNameText.text = $"{activeStage.stageName}";
        stageNumberText.text = $"{activeStage.allLevels[levelIndex].levelName}-{subLevelIndex + 1}";

        bool isLocked = activeStage.allLevels[levelIndex].waveDatas[subLevelIndex].isLocked;
        stageLock.SetActive(isLocked);
        feeText.text = $"{activeStage.allLevels[levelIndex].priceFee.amount}";

        playButton.interactable = !isLocked;
    }

    private void PlayGame()
    {
        SceneManager.LoadSceneAsync("Gameplay");
    }
}