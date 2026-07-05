using UnityEngine;
using UnityEngine.UI;

public class DailyRewardWidget : Widget
{
    [SerializeField] private Button closeButton;

    [SerializeField] private DailyRewardCard[] allCards;

    protected override void Start()
    {
        base.Start();

        closeButton.onClick.AddListener(() => CloseWidget());
    }
}