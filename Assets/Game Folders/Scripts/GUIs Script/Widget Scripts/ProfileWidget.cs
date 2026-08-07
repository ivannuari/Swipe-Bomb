using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProfileWidget : Widget
{
    [SerializeField] private TMP_Text usernameText;
    [SerializeField] private TMP_Text levelText;

    [SerializeField] private Slider levelSlider;
    [SerializeField] private TMP_Text sliderText;

    [SerializeField] private Image rankImage;
    [SerializeField] private TMP_Text rankText;

    [SerializeField] private Button closeButton;
    [SerializeField] private TMP_InputField usernameInputfield;

    private void OnEnable()
    {
        SetupUserData();
    }

    private void SetupUserData()
    {
        UserData userData = GameManager.Instance.GetUserData();

        usernameText.text = userData.username;
        levelText.text = userData.level.ToString();
        rankText.text = userData.rank.ToString();
    }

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