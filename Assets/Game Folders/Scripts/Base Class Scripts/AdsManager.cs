using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using System;
using UnityEngine;

public class AdsManager : MonoBehaviour
{
    [SerializeField] private string interstitialId;
    [SerializeField] private string rewardedId;

    public bool isTest = false;

    private string interstitialIdTest = "ca-app-pub-3940256099942544/1033173712";
    private string rewardedIdTest = "ca-app-pub-3940256099942544/5224354917";

    private RewardedAd rewardedAd;
    private InterstitialAd interstitialAd;

    public static event Action<AdsCondition, bool> OnRewardedAdsCallbacks;
    public static event Action OnInterstitialAdsClosed;

    private void Awake()
    {
        MobileAds.Initialize((InitializationStatus initstatus) =>
        {
            if (initstatus == null)
            {
                Debug.LogError($"ERROR: Google Mobile Ads initialization failed.");
                return;
            }

            if (isTest) 
            {
                interstitialId = interstitialIdTest;
                rewardedId = rewardedIdTest;
            }

            LoadRewardedAds();
            LoadInterstitialAds();
        });
    }

    private void LoadRewardedAds()
    {
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
        }

        AdRequest adRequest = new AdRequest();

        RewardedAd.Load(rewardedId, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null)
            {
                Debug.LogWarning($"WARNING: Failed to load rewarded ads!");
                return;
            }
            // The ad loaded successfully.
            rewardedAd = ad;
        });
    }

    private void LoadInterstitialAds()
    {
        if (interstitialAd != null)
        {
            interstitialAd.OnAdFullScreenContentClosed -= InterstitialAdsClosed;
            interstitialAd.OnAdFullScreenContentFailed -= InterstitialAdsFailed;

            interstitialAd.Destroy();
            interstitialAd = null;
        }

        var adRequest = new AdRequest();

        InterstitialAd.Load(interstitialId, adRequest, (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null)
            {
                Debug.LogWarning($"WARNING: Failed to load Interstitial ads!");
                return;
            }
            // The ad loaded successfully.
            interstitialAd = ad;
            interstitialAd.OnAdFullScreenContentClosed += InterstitialAdsClosed;
            interstitialAd.OnAdFullScreenContentFailed += InterstitialAdsFailed;
        });
    }

    private void InterstitialAdsClosed()
    {
        LoadInterstitialAds();
        OnInterstitialAdsClosed?.Invoke();
    }

    private void InterstitialAdsFailed(AdError error)
    {
        Debug.LogWarning($"WARNING: cause {error}");

        LoadInterstitialAds();
        OnInterstitialAdsClosed?.Invoke();
    }

    public void RequestForAds(AdsCondition condition)
    {
        if (rewardedAd != null)
        {
            if (rewardedAd.CanShowAd())
            {
                rewardedAd.Show((GoogleMobileAds.Api.Reward reward) =>
                {
                    MobileAdsEventExecutor.ExecuteInUpdate(() =>
                    {
                        OnRewardedAdsCallbacks?.Invoke(condition, true);
                    });
                });
            }
            else
            {
                Debug.Log("Rewarded Ads cannot be showed!");
                OnRewardedAdsCallbacks?.Invoke(condition, false);
            }
        }

        LoadRewardedAds();
    }

    public void RequestInterstitialAds()
    {
        if (interstitialAd != null)
        {
            if (interstitialAd.CanShowAd())
            {
                interstitialAd.Show();
            }
            else
            {
                Debug.Log("Interstitial Ads cannot showed!");
                OnInterstitialAdsClosed?.Invoke();
            }
        }
        else
        {
            LoadInterstitialAds();
        }
    }
}
