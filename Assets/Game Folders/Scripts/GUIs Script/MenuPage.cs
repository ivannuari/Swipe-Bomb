using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPage : Page
{
    [SerializeField] private Button playButton;

    [SerializeField] private Button homeButton;
    [SerializeField] private Button mapsButton;
    [SerializeField] private Button battleButton;
    [SerializeField] private Button eventButton;
    [SerializeField] private Button profileButton;

    [SerializeField] private Button dailyLoginButton;

    protected override void Start()
    {
        base.Start();

        playButton.onClick.AddListener(() => { PlayGame(); });
    }

    private void PlayGame()
    {
        SceneManager.LoadSceneAsync("Gameplay");
    }
}
