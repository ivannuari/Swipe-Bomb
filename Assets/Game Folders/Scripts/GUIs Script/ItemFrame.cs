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
        Sprite _iconSprite = null;
        switch (item.currenciesType)
        {
            case CurrenciesType.Coin:
                _iconSprite = await GameManager.Instance.GetSprite("COIN");
                break;
            case CurrenciesType.Gem:
                _iconSprite = await GameManager.Instance.GetSprite("GEM");
                break;
            case CurrenciesType.Coins:
                _iconSprite = await GameManager.Instance.GetSprite("COINS");
                break;
            case CurrenciesType.Gems:
                _iconSprite = await GameManager.Instance.GetSprite("GEMS");
                break;
        }
        
        if (_iconSprite != null) icon.sprite = _iconSprite; 
    }
}