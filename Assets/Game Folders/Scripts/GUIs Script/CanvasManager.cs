using System;
using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    private Page[] allPages;
    private Widget[] allWidgets;

    private void Awake()
    {
        allPages = GetComponentsInChildren<Page>(true);
        allWidgets = GetComponentsInChildren<Widget>(true);
    }

    private void Start()
    {
        GameManager.Instance.OnStateChanged += Instance_OnStateChanged;
        GameManager.Instance.OnWidgetOpened += Instance_OnWidgetOpened;
    }

    private void Instance_OnWidgetOpened(WidgetName widgetName, object T)
    {
        var _findWidget = Array.Find(allWidgets, x => x.widgetName == widgetName);
        if (_findWidget != null) 
        {
            _findWidget.gameObject.SetActive(true); 
            _findWidget.SetupWidget(T);
        }
    }

    private void OnDestroy()
    {
        GameManager.Instance.OnStateChanged -= Instance_OnStateChanged;
        GameManager.Instance.OnWidgetOpened -= Instance_OnWidgetOpened;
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
            case GameState.Quest:
                OpenPage(PageName.Quest);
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
