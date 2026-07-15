using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Instance;

    private GameData _data;

    public Bomb bombPrefab;

    [SerializeField] private Transform enemySpawnerPosition;
    [SerializeField] private Enemy[] enemyPrefab;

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
    public event Action<Vector2> OnCannonMoved;
    public event Action<int> OnWavesStarted;
    public event Action<float,float> OnHpUpdated;
    public event Action OnBossAppeared;
    public event Action OnBossDie;

    private void Awake()
    {
        wavesHandler = GetComponent<WavesHandler>();

        _data = GameManager.Instance.GetGameData();
        if (Instance == null) { Instance = this; }

        currentBombDamage = _data.activeBomb.damage;
        currentBombExplotion = _data.activeBomb.explotionRadius;
        bombPrefab.SetData(_data.activeBomb);

        currentHp = _data.maxHp;
    }

    private void Start()
    {
        StartWaves();

        OnHpUpdated?.Invoke(currentHp, _data.maxHp);
    }

    private async void StartWaves()
    {
        if (isBossAppear) 
        {
            //end game
            return;
        }

        wavesNumber++;

        var _waves = wavesHandler.GetWavesLevel(_data.currentLevel);

        if (wavesNumber < 11)
        {
            var _wavesSO = _waves.waveData.waveDatas[wavesNumber - 1];
            string _enemyKey = _wavesSO.enemyData.enemyPath;

            Enemy _enemyPrefab = await GameManager.Instance.GetEnemy(_enemyKey);

            for (int i = 0; i < _wavesSO.count; i++)
            {
                Enemy e = Instantiate(_enemyPrefab, enemySpawnerPosition.position, Quaternion.identity);
                e.SetModifier(_data.currentLevel, wavesNumber);
            }

            OnWavesStarted?.Invoke(wavesNumber);
        }
        else
        {
            var _bossSO = _waves.waveData.BossData;
            string _bossKey = _bossSO.enemyData.enemyPath;

            Enemy _bossPrefab = await GameManager.Instance.GetEnemy(_bossKey);
            Enemy e = Instantiate(_bossPrefab, enemySpawnerPosition.position, Quaternion.identity);
            e.SetBoss();

            isBossAppear = true;
            OnBossAppeared?.Invoke();
        }

        StartCoroutine(NextWaves());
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

    public void MoveCannon(Vector2 forceData)
    {
        OnCannonMoved?.Invoke(forceData);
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