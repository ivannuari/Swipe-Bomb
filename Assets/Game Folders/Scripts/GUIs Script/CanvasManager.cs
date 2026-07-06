using System;
using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    private Page[] allPages;

    private void Awake()
    {
        allPages = GetComponentsInChildren<Page>(true);
    }

    private void Start()
    {
        GameManager.Instance.OnStateChanged += Instance_OnStateChanged;
    }

    private void OnDestroy()
    {
        GameManager.Instance.OnStateChanged -= Instance_OnStateChanged;
    }

    private void Instance_OnStateChanged(GameState newState)
    {
        switch (newState)
        {
            case GameState.Loader:
                break;
            case GameState.Menu:
                OpenPage(PageName.Menu);
                break;
            case GameState.Options:
                OpenPage(PageName.Options);
                break;
            case GameState.Quit:
                break;
            case GameState.Game:
                OpenPage(PageName.Game);
                break;
            case GameState.EndGame:
                OpenPage(PageName.EndGame);
                break;
            case GameState.Shop:
                OpenPage(PageName.Shop);
                break;
            case GameState.Maps:
                OpenPage(PageName.Maps);
                break;
            case GameState.Ranking:
                OpenPage(PageName.Ranking);
                break;
        }
    }

    private void OpenPage(PageName pageName)
    {
        foreach (var p in allPages)
        {
            p.ClosePage();
        }

        var _findPage = Array.Find(allPages, x => x.pageName == pageName);
        if(_findPage != null) { _findPage.gameObject.SetActive(true); }
    }
}
