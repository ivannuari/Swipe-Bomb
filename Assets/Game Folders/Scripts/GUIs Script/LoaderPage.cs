using UnityEngine;
using UnityEngine.SceneManagement;

public class LoaderPage : Page
{
    protected override void Start()
    {
        base.Start();

        GameManager.Instance.OnGameStarted += Instance_OnGameStarted;
    }

    private void OnDestroy()
    {
        GameManager.Instance.OnGameStarted -= Instance_OnGameStarted;
    }

    private void Instance_OnGameStarted()
    {
        SceneManager.LoadSceneAsync("Main Menu");
    }
}
