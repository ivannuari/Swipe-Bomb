using UnityEngine;

public class RankingPage : Page
{
    [SerializeField] private RankingCard[] topThreeCards;

    [SerializeField] private RankingCard cardPrefab;
    [SerializeField] private Transform cardContent;
}
