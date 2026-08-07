using UnityEngine;

[CreateAssetMenu(fileName = "New Stage", menuName = "New/Stage")]
public class StageSO : ScriptableObject
{
    public string stageName;
    public GameObject stageObject;

    public StageLevel[] allLevels;

    [System.Serializable]
    public struct StageLevel
    {
        public string levelName;
        public Reward priceFee;
        public WaveData[] waveDatas;
        public WaveData BossData;
    }
}
