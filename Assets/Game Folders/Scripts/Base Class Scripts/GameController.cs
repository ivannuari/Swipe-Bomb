using System;
using System.Collections;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Instance;

    [SerializeField] private GameData _data;

    public Bomb bombPrefab;
    public Cannon cannonPrefab;

    [SerializeField] private Transform enemySpawnerPosition;

    [SerializeField] private float currentHp;
    [SerializeField] private float currentBombDamage;
    [SerializeField] private float currentBombExplotion;

    private bool isBossAppear = false;
    private bool isWin = false;

    [SerializeField] private GameObject[] allFxs;

    [SerializeField] private int wavesNumber = 0;
    [SerializeField] private int enemyCount = 0;

    private WavesHandler wavesHandler;

    public event Action<SwipeData> OnSwiped;
    public event Action<Vector2> OnCannonControlled;
    public event Action<int> OnWavesStarted;
    public event Action<float,float> OnHpUpdated;
    public event Action OnBossAppeared;
    public event Action OnBossDie;

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
        wavesHandler = GetComponent<WavesHandler>();
        _data = GameManager.Instance.GetGameData();

        currentBombDamage = _data.activeBomb.combat.damage;
        currentBombExplotion = _data.activeBomb.combat.explotionRadius;
        
        bombPrefab.SetData(_data.activeBomb);

        currentHp = _data.maxHp;
    }

    private void Start()
    {
        StartWaves();

        OnHpUpdated?.Invoke(currentHp, _data.maxHp);
    }

    private void StartWaves()
    {
        if (isBossAppear) 
        {
            //end game
            return;
        }
    }

    IEnumerator NextWaves()
    {
        yield return new WaitForSeconds(25f);
        StartWaves();
    }

    public void Swipe(SwipeData data)
    {
        OnSwiped?.Invoke(data);
    }

    public void BossDie()
    {
        OnBossDie?.Invoke();
        GameManager.Instance.ChangeState(GameState.EndGame);
    }

    public void ControlCannon(Vector2 forceData)
    {
        OnCannonControlled?.Invoke(forceData);
    }

    public bool IsPlayerWin() { return isWin; }
    public GameObject GetExplotionFx() { return allFxs[0]; }
    public void EnemyDie() { enemyCount++; }
    public float GetBombDamage() { return currentBombDamage; }
    public float GetBombExplotion() {  return currentBombExplotion; }


    public void UpgradeDamage()
    {
        
    }

    public void TakeDamage(int enemyDamage)
    {
        currentHp -= enemyDamage;
        OnHpUpdated?.Invoke(currentHp, _data.maxHp);
    }
}


[System.Serializable]
public class SwipeData
{
    public Vector2 startPos;
    public Vector2 endPos;
    public float distance;    // 0.0 - 1.0 (normalized power)
    public float normalizedX; // -1.0 kiri, +1.0 kanan
}