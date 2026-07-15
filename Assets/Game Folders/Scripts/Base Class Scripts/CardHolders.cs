using System;
using UnityEngine;

public class CardHolders : MonoBehaviour
{
    [SerializeField] private Card[] allCards; 
}


[Serializable]
public class Card
{
    [Serializable]
    public struct CardProgression
    {
        public int level;
        public int price;
        public bool isLock; 
    }

    public string cardName;
    public int currentLevel;
    public UpgradeCardType cardType;
    public CardProgression[] cardCondition;
}