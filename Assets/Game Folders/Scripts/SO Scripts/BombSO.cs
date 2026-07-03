using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName = "New Bomb",menuName = "New/Bomb")]
public class BombSO : ScriptableObject
{
    public string bombName;
    public float damage;
    public float explotionRadius;
    public BombEffect fx;
    [Range(0f,100f)] public float criticalChances;
}

public enum BombEffect
{
    Normal,
    Burn,
    Slow
}
