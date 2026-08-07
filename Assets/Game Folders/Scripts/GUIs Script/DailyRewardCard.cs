using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DailyRewardCard : MonoBehaviour
{
    public int day;
    public int amount;

    [SerializeField] private TMP_Text dayText;
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text amountText;

    [SerializeField] private GameObject claimCover;
    [SerializeField] private GameObject activeCover;
    [SerializeField] private GameObject lockCover;

    private Reward[] rewards;

    private void OnEnable()
    {
        dayText.text = $"Day {day}";
    }

    public async void SetupCard(Reward[] allRewards)
    {
        rewards = allRewards;

        Sprite _sprite = null;
        switch (allRewards[0].currenciesType)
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
        amountText.text = allRewards[0].amount.ToString();
    }

    public void SetClaimed()
    {
        claimCover.SetActive(true);
        activeCover.SetActive(false);
        lockCover.SetActive(false);

        GetButton().interactable = false;
    }

    public void SetClaimable()
    {
        claimCover.SetActive(false);
        activeCover.SetActive(true);
        lockCover.SetActive(false);

        GetButton().interactable = true;
    }

    public void SetLocked()
    {
        claimCover.SetActive(false);
        activeCover.SetActive(false);
        lockCover.SetActive(true);

        GetButton().interactable = false;
    }

    public Button GetButton()
    {
        return GetComponent<Button>();
    }

    public void ClaimReward()
    {
        GameManager.Instance.ShowWidget(WidgetName.GetItem, rewards);
    }
}
