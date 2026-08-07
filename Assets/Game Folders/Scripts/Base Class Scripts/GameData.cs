using UnityEngine;

[System.Serializable]
public class GameData
{
    public StageSO activeStage;
    public CannonSO activeCannon;
    public BombSO activeBomb;

    public int currentLevel;
    public float maxHp;
}
