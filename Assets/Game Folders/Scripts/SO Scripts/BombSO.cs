using UnityEngine;
using System;
using System.Globalization;

[CreateAssetMenu(fileName = "New Bomb",menuName = "New/Bomb")]
public class BombSO : ScriptableObject
{
    public Identity indentity;
    public Progression progression;
    public Combat combat;
}


[Serializable]
public class Identity
{
    public string id;
    public string name;
    public string description;
    public Rarity rarity;
}


[Serializable]
public class Progression
{
    public int level;
    public int maxLevel;
    public Reward upgradeCost;
    public Reward sellValue;
}


[Serializable]
public class Combat
{
    public float damage;
    public float explotionRadius;
    public float criticalChance;
    public float criticalMultiplier;
    public float throwforce;
    public float projectileSpeed;
    public float fuseTime;
}