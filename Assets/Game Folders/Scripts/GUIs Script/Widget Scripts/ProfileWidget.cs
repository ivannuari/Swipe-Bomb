using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProfileWidget : Widget
{
    [SerializeField] private Button closeButton;
    [SerializeField] private TMP_InputField usernameInputfield;

    protected override void Start()
    {
        base.Start();

        AdsManager.OnRewardedAdsCallbacks += AdsManager_OnRewardedAdsCallbacks;

        closeButton.onClick.AddListener(CloseWidget);
        usernameInputfield.onEndEdit.AddListener(ChangeName);
        usernameInputfield.text = GameManager.Instance.GetUserData().username;
    }

    private void OnDestroy()
    {
        AdsManager.OnRewardedAdsCallbacks -= AdsManager_OnRewardedAdsCallbacks;
    }

    private void AdsManager_OnRewardedAdsCallbacks(AdsCondition condition, bool isSuccess)
    {
        if (condition == AdsCondition.ChangeName)
        {
            if (isSuccess)
            {
                //Change Name
                GameManager.Instance.ChangeUsername(usernameInputfield.text);
            }
        }
    }

    private void ChangeName(string value)
    {
        GameManager.Instance.GetAds().RequestForAds(AdsCondition.ChangeName);
    }
}