using System;
using UnityEngine;

public class WavesHandler : MonoBehaviour
{
    [System.Serializable]
    public class Waves
    {
        public int level;
        public WavesSO waveData;
    }

    [SerializeField] private Waves[] waveDatas;

    public Waves GetWavesLevel(int level)
    {
        var _find = Array.Find(waveDatas, x => x.level == level);
        if (_find == null) { return null; }

        return _find;
    }
}
