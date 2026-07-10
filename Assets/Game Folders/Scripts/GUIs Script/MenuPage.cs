using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPage : Page
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button profileButton;

    [SerializeField] private Button dailyLoginButton;

    protected override void Start()
    {
        base.Start();

        playButton.onClick.AddListener(() => { PlayGame(); });
        profileButton.onClick.AddListener(() => GameManager.Instance.ShowWidget(WidgetName.Profile, null));
        dailyLoginButton.onClick.AddListener(() => GameManager.Instance.ShowWidget(WidgetName.DailyReward, null));
    }

    private void PlayGame()
    {
        SceneManager.LoadSceneAsync("Gameplay");
    }
}
