using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameState currentState = GameState.Loader;

    [SerializeField] private UserData userData;
    [SerializeField] private UserEconomy userEconomy;
    [SerializeField] private GameData gameData;

    [SerializeField] private StageSO[] allStages;
    
    private AdsManager _ads;
    private QuestManager _quest;

    public delegate void ChangeStateDelegate(GameState newState);
    public event ChangeStateDelegate OnStateChanged;

    public delegate void GameStartDelegate();
    public event GameStartDelegate OnGameStarted;

    public delegate void UserDataDelegate(UserData data);
    public event UserDataDelegate OnUserDataUpdated;

    public delegate void CurrenciesDelegate(CurrenciesType type, int amount);
    public event CurrenciesDelegate OnCurrenciesUpdated;

    public event Action<WidgetName, object> OnWidgetOpened;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else 
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);

        _ads = GetComponent<AdsManager>();
        _quest = GetComponentInChildren<QuestManager>();
    }

    private async void Start()
    {
        AuthenticationHandler.OnSignedIn += AuthenticationHandler_OnSignedIn;

        await AuthenticationHandler.InitializeServicesAsync();
    }

    private void OnDestroy()
    {
        AuthenticationHandler.OnSignedIn -= AuthenticationHandler_OnSignedIn;
    }

    private async void AuthenticationHandler_OnSignedIn()
    {
        string userId = AuthenticationService.Instance.PlayerId;
        userData = await CloudSave.LoadPublicData<UserData>(userId);
        
        if(userData == null)
        {
            userData = new UserData();
            userData.CreateNewUser(userId);
            await CloudSave.SavePublicData(userId, userData);
        }

        userEconomy = new UserEconomy();
        userEconomy.ConfigureEconomy();
        OnGameStarted?.Invoke();
    }

    public void ChangeState(GameState newState)
    {
        if(newState == currentState) { return; }
        currentState = newState;

        OnStateChanged?.Invoke(currentState);
    }

    public void ShowWidget(WidgetName widgetName,object T)
    {
        OnWidgetOpened?.Invoke(widgetName, T);
    }

    public async void ChangeUsername(string newName)
    {
        userData.username = newName;
        await CloudSave.SavePublicData(userData.userId, userData);

        OnUserDataUpdated?.Invoke(userData);
    }

    public StageSO GetStageByIndex(int biomeIndex)
    {
        return allStages[biomeIndex];
    }

    public void SetGameData(GameData newData)
    {
        gameData = newData;
    }

    public async Task<Enemy> GetEnemy(string key)
    {
        AsyncOperationHandle<GameObject> handle = Addressables.LoadAssetAsync<GameObject>(key);
        GameObject enemy = await handle.Task;

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            return enemy.GetComponent<Enemy>();
        }
        else
        {
            Debug.LogError($"Gagal load asset dengan key: {key}");
            return null;
        }
    }

    public async Task<Sprite> GetSprite(string key)
    {
        AsyncOperationHandle<Sprite> handle = Addressables.LoadAssetAsync<Sprite>(key);
        var gambar = await handle.Task;

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            return gambar;
        }
        else
        {
            Debug.LogError($"Gagal load gambar dengan key: {key}");
            return null;
        }
    }

    public void UpdateBalance(CurrenciesType tipe, int totalAmount)
    {
        OnCurrenciesUpdated?.Invoke(tipe, totalAmount);
    }

    public UserData GetUserData() { return userData; }
    public UserEconomy GetUserEconomy() { return userEconomy; }
    public GameData GetGameData() { return gameData; }
    public AdsManager GetAds() => _ads;
    public QuestManager GetQuest() => _quest;
}