using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPage : Page
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button profileButton;

    [SerializeField] private Button bombCollectionButton;
    [SerializeField] private Button cannonCollectionButton;

    [SerializeField] private StageSO activeStage;
    private int stageIndex = 0;

    [SerializeField] private TMP_Text stageName;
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
            stageIndex++;
            if(stageIndex > 2) { stageIndex = 0; }
        }
        else
        {
            stageIndex--;
            if(stageIndex < 0) { stageIndex = 2; }
        }

        SetupStage();
    }

    private void SetupStage()
    {
        activeStage = GameManager.Instance.GetStageByIndex(stageIndex);
        stageName.text = activeStage.name;
        stageLock.SetActive(activeStage.isLocked);
    }

    private void PlayGame()
    {
        SceneManager.LoadSceneAsync("Gameplay");
    }
}
