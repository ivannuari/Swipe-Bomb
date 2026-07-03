using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;

public class AuthenticationHandler
{
    public static event Action OnSignedIn;
    public static event Action OnSignedOut;
    public static event Action OnSessionExpired;
    public static event Action<string> OnSignInFailed;

    public static async Task InitializeServicesAsync()
    {
        if (UnityServices.State == ServicesInitializationState.Initialized)
            return;

        try
        {
            await UnityServices.InitializeAsync();
            SetupAuthEventHandlers();
            Debug.Log("UGS berhasil diinisialisasi. State: " + UnityServices.State);

            await InitializeAndSignInAnonymouslyAsync();
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    private static void SetupAuthEventHandlers()
    {
        AuthenticationService.Instance.SignedIn -= HandleSignedIn;
        AuthenticationService.Instance.SignInFailed -= HandleSignInFailed;
        AuthenticationService.Instance.SignedOut -= HandleSignedOut;
        AuthenticationService.Instance.Expired -= HandleExpired;

        AuthenticationService.Instance.SignedIn += HandleSignedIn;
        AuthenticationService.Instance.SignInFailed += HandleSignInFailed;
        AuthenticationService.Instance.SignedOut += HandleSignedOut;
        AuthenticationService.Instance.Expired += HandleExpired;
    }

    private static void HandleSignedIn()
    {
        Debug.Log($"Signed in. PlayerId: {AuthenticationService.Instance.PlayerId}");
        OnSignedIn?.Invoke();
    }

    private static void HandleSignInFailed(RequestFailedException err)
    {
        Debug.LogError("Sign-in gagal: " + err.Message);
        OnSignInFailed?.Invoke(err.Message);
    }

    private static void HandleSignedOut()
    {
        Debug.Log("Player signed out.");
        OnSignedOut?.Invoke();
    }

    private static void HandleExpired()
    {
        Debug.Log("Sesi player expired, perlu sign-in ulang.");
        OnSessionExpired?.Invoke();
    }

    //sign in sebagai anonymous
    public static async Task InitializeAndSignInAnonymouslyAsync()
    {
        await InitializeServicesAsync();

        if (AuthenticationService.Instance.IsSignedIn)
        {
            Debug.Log("Sudah signed in sebelumnya. PlayerId: " + AuthenticationService.Instance.PlayerId);
            return;
        }

        try
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
        catch (AuthenticationException ex)
        {
            Debug.LogException(ex);
        }
        catch (RequestFailedException ex)
        {
            Debug.LogException(ex);
        }
    }

    //sign up dengan username dan password
    public async Task SignUpWithUsernamePasswordAsync(string username, string password,
        Action onSuccess = null, Action<string> onError = null)
    {
        try
        {
            await AuthenticationService.Instance.SignUpWithUsernamePasswordAsync(username, password);
            onSuccess?.Invoke();
        }
        catch (AuthenticationException ex)
        {
            onError?.Invoke(ex.Message);
        }
        catch (RequestFailedException ex)
        {
            onError?.Invoke(ex.Message);
        }
    }

    //sign in dengan username dan password
    public async Task SignInWithUsernamePasswordAsync(string username, string password,
        Action onSuccess = null, Action<string> onError = null)
    {
        try
        {
            await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(username, password);
            onSuccess?.Invoke();
        }
        catch (AuthenticationException ex)
        {
            onError?.Invoke(ex.Message);
        }
        catch (RequestFailedException ex)
        {
            onError?.Invoke(ex.Message);
        }
    }

    //menambah username dan password
    public async Task AddUsernamePasswordAsync(string username, string password,
        Action onSuccess = null, Action<string> onError = null)
    {
        try
        {
            await AuthenticationService.Instance.AddUsernamePasswordAsync(username, password);
            onSuccess?.Invoke();
        }
        catch (AuthenticationException ex)
        {
            onError?.Invoke(ex.Message);
        }
        catch (RequestFailedException ex)
        {
            onError?.Invoke(ex.Message);
        }
    }

    public void SignOut(bool clearCredentials = false)
    {
        AuthenticationService.Instance.SignOut(clearCredentials);
    }
}
