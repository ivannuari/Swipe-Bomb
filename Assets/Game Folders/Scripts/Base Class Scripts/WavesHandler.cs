using System;
using UnityEngine;

public class WavesHandler : MonoBehaviour
{
    

    [SerializeField] private StageSO[] waveDatas;

    public Waves GetWavesLevel(int level)
    {
        /*var _find = Array.Find(waveDatas, x => x.level == level);
        if (_find == null) { return null; }

        return _find;*/

        return null;
    }
}