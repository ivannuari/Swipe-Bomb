using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameState currentState = GameState.Loader;

    [SerializeField] private UserData userData;
    [SerializeField] private GameData gameData;

    public delegate void ChangeStateDelegate(GameState newState);
    public event ChangeStateDelegate OnStateChanged;

    public delegate void GameStartDelegate();
    public event GameStartDelegate OnGameStarted;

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

        OnGameStarted?.Invoke();
    }

    public void ChangeState(GameState newState)
    {
        if(newState == currentState) { return; }
        currentState = newState;

        OnStateChanged?.Invoke(currentState);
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

    public UserData GetUserData() { return userData; }
    public GameData GetGameData() { return gameData; }
}