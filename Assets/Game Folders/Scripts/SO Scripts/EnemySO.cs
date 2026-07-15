using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy",menuName = "New/Enemy")]
public class EnemySO : ScriptableObject
{
    public EnemyType enemyType;
    public string enemyName;
    public string enemyPath;
    public int enemyLevel;
    public int enemyHp;
    public int enemyDamage;

    [Range(0.85f,3f)] public float enemySpeed;
    [Range(0.2f,5f)] public float enemyReactionTime;
}

public enum EnemyType
{
    Minion,
    MidBoss,
    Boss
}
