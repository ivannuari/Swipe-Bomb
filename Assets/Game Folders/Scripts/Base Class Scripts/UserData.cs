using System;

[System.Serializable]
public class UserData
{
    public string username;
    public string userId;
    public string userPicture;
    public int level;

    public void CreateNewUser(string userId)
    {
        username = $"Guest{UnityEngine.Random.Range(000, 999)}";
        this.userId = userId;
        userPicture = "default";
        level = 0;
    }
}