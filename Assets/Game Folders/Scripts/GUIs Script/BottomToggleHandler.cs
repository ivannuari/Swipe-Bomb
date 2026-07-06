using UnityEngine;
using UnityEngine.UI;

public class BottomToggleHandler : MonoBehaviour
{
    [SerializeField] private Toggle shopToggle;
    [SerializeField] private Toggle mapsToggle;
    [SerializeField] private Toggle menuToggle;
    [SerializeField] private Toggle rankingToggle;
    [SerializeField] private Toggle optionsToggle;

    private void Start()
    {
        shopToggle.onValueChanged.AddListener((isOn)=> { ShowPanel(isOn, GameState.Shop); });
        mapsToggle.onValueChanged.AddListener((isOn)=> { ShowPanel(isOn, GameState.Maps); });
        menuToggle.onValueChanged.AddListener((isOn)=> { ShowPanel(isOn, GameState.Menu); });
        rankingToggle.onValueChanged.AddListener((isOn)=> { ShowPanel(isOn, GameState.Ranking); });
        optionsToggle.onValueChanged.AddListener((isOn)=> { ShowPanel(isOn, GameState.Options); });
    }

    private void ShowPanel(bool isOn, GameState state)
    {
        if (isOn) 
        {
            GameManager.Instance.ChangeState(state);
        }
    }
}
