using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardPrefab : MonoBehaviour
{
    [SerializeField] private UpgradeCardType cardType;

    [SerializeField] private Button upgradeButton;
    [SerializeField] private TMP_Text valueText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private GameObject lockCover;

    private void Start()
    {
        upgradeButton.onClick.AddListener(Upgrade);
    }

    private void Upgrade()
    {
        if (GameManager.Instance.GetUserEconomy().coin > 100)
        {
            GameController.Instance.UpgradeDamage();
        }
    }
}
