using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryPanel : MonoBehaviour
{
    [SerializeField] private Button claimButton;
    [SerializeField] private Button claim2xButton;
    [SerializeField] private Button homeButton;

    [SerializeField] private Reward[] allRewards;

    [SerializeField] private ItemFrame itemPrefab;
    [SerializeField] private Transform content;
     
    private void Start()
    {
        claimButton.onClick.AddListener(Claim);
        claim2xButton.onClick.AddListener(Claim2x);
        homeButton.onClick.AddListener(() => SceneManager.LoadSceneAsync("Main Menu"));

        ShowRewards();
    }

    private void ShowRewards()
    {
        foreach (var item in allRewards)
        {
            var card = Instantiate(itemPrefab, content);
            card.SetupCard(item);
        }
    }

    private void Claim2x()
    {
        GameManager.Instance.GetAds().RequestForAds(AdsCondition.DoubleReward);
    }

    private void Claim()
    {
    }
}
