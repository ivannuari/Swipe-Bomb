using UnityEngine;

[CreateAssetMenu(fileName = "New Waves", menuName = "New/Waves")]
public class WavesSO : ScriptableObject
{
    public int level;
    public WaveData[] waveDatas;
    public WaveData BossData;
}

[System.Serializable]
public class WaveData
{
    public EnemySO enemyData;
    public int count;
    public bool isLocked;
}