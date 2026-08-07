using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GetItemWidget : Widget
{
    [SerializeField] private Button closeButton;

    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text amountText;

    private Reward[] allRewards;
    private int activeReward = 0;

    protected override void Start()
    {
        base.Start();
        closeButton.onClick.AddListener(() => 
        {
            if (activeReward <= allRewards.Length)
            {
                CloseWidget();
            }
            else
            {
                SetCard(allRewards[activeReward]);
            }
        });
    }

    public override void SetupWidget(object param)
    {
        if (param is Reward[] _rewards)
        {
            SetupItemCards(_rewards);
        }
    }

    private void SetupItemCards(Reward[] _reward)
    {
        allRewards = _reward;
        SetCard(_reward[activeReward]);
    }

    private async void SetCard(Reward reward)
    {
        Sprite _sprite = null;
        switch (reward.currenciesType)
        {
            case CurrenciesType.Coin:
                _sprite = await GameManager.Instance.GetSprite("COIN");
                break;
            case CurrenciesType.Gem:
                _sprite = await GameManager.Instance.GetSprite("GEM");
                break;
            case CurrenciesType.Item:
                break;
            case CurrenciesType.Coins:
                _sprite = await GameManager.Instance.GetSprite("COINS");
                break;
            case CurrenciesType.Gems:
                _sprite = await GameManager.Instance.GetSprite("GEMS");
                break;
        }

        iconImage.sprite = _sprite;
        amountText.text = $"{reward.amount}";

        GameManager.Instance.GetUserEconomy().AddCurrencies(reward);

        activeReward++;
    }
}