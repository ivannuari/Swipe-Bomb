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
        var data = GameManager.Instance.GetUserData();
        usernameText.text = data.username;
        levelText.text = $"Lv.{data.level}";
    }
}