using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemFrame : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text amountText;
    private Image haloImage;

    private void Awake()
    {
        haloImage = GetComponent<Image>();
    }

    public async void SetupCard(Reward item)
    {
        amountText.text = item.amount.ToString();
        switch (item.currenciesType)
        {
            case CurrenciesType.Coin:
                icon.sprite = await GameManager.Instance.GetSprite("COIN");
                break;
            case CurrenciesType.Gem:
                icon.sprite = await GameManager.Instance.GetSprite("GEM");
                break;
        }
    }
}
