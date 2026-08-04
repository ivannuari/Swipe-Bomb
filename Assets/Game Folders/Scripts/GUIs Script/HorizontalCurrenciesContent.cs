using TMPro;
using UnityEngine;

public class HorizontalCurrenciesContent : MonoBehaviour
{
    [SerializeField] private TMP_Text labelCoin;
    [SerializeField] private TMP_Text labelGem;

    private int currentCoin;
    private int currentGem;

    private void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCurrenciesUpdated += Instance_OnCurrenciesUpdated;
            
            UserEconomy _eco = GameManager.Instance.GetUserEconomy();
            UpdateCurrencies(_eco.coin, _eco.gem);
        }

    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCurrenciesUpdated -= Instance_OnCurrenciesUpdated;
        }
    }

    private void Instance_OnCurrenciesUpdated(CurrenciesType type, int totalAmount)
    {
        switch (type)
        {
            case CurrenciesType.Coin:
                labelCoin.text = totalAmount.ToString();
                break;
            case CurrenciesType.Gem:
                labelGem.text = totalAmount.ToString();
                break;
        }
    }

    private void UpdateCurrencies(int coin, int gem)
    {
        currentCoin += coin;
        currentGem += gem;

        labelCoin.text = currentCoin.ToString();
        labelGem.text = currentGem.ToString();
    }
}
