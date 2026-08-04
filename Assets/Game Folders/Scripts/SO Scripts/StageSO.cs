using UnityEngine;

[CreateAssetMenu(fileName = "New Stage", menuName = "New/Stage")]
public class StageSO : ScriptableObject
{
    public string stageName;
    public GameObject stageObject;

    public bool isLocked;

    public StageLevel[] allLevels;

    [System.Serializable]
    public struct StageLevel
    {
        public string levelName;
        public int level;
        public bool isLocked;
        public WaveData[] waveDatas;
        public WaveData BossData;
    }
}
