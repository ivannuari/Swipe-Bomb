using UnityEngine;

public class WavesHandler : MonoBehaviour
{
    [System.Serializable]
    public class WaveData
    {
        public EnemySO enemyData;
        public int count;
    }

    [SerializeField] private WaveData[] waveDatas;
}
