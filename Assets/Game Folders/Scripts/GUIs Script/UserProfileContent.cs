using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UserProfileContent : MonoBehaviour
{
    [SerializeField] private TMP_Text usernameText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private Image userProfileImage;

    private void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnUserDataUpdated += Instance_OnUserDataUpdated;

            var data = GameManager.Instance.GetUserData();
            Instance_OnUserDataUpdated(data);
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnUserDataUpdated -= Instance_OnUserDataUpdated;
        }
    }

    private void Instance_OnUserDataUpdated(UserData data)
    {
        usernameText.text = data.username;
        levelText.text = $"Lv.{data.level}";
    }
}