using UnityEngine;
using UnityEngine.UI;

public class BottomToggleHandler : MonoBehaviour
{
    [SerializeField] private Toggle shopToggle;
    [SerializeField] private Toggle mapsToggle;
    [SerializeField] private Toggle menuToggle;
    [SerializeField] private Toggle rankingToggle;
    [SerializeField] private Toggle questToggle;

    private void Start()
    {
        shopToggle.onValueChanged.AddListener((isOn)=> { ShowPanel(isOn, GameState.Shop); });
        mapsToggle.onValueChanged.AddListener((isOn)=> { ShowPanel(isOn, GameState.Maps); });
        menuToggle.onValueChanged.AddListener((isOn)=> { ShowPanel(isOn, GameState.Menu); });
        rankingToggle.onValueChanged.AddListener((isOn)=> { ShowPanel(isOn, GameState.Ranking); });
        questToggle.onValueChanged.AddListener((isOn)=> { ShowPanel(isOn, GameState.Quest); });
    }

    private void ShowPanel(bool isOn, GameState state)
    {
        if (isOn) 
        {
            GameManager.Instance.ChangeState(state);
        }
    }
}
