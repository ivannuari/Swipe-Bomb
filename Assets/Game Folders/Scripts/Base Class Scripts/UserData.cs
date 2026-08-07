using System;

[Serializable]
public class UserData
{
    public string username;
    public string userId;
    public string userPicture;
    public Rank rank;
    public int level;

    public void CreateNewUser(string userId)
    {
        username = $"Guest{UnityEngine.Random.Range(000, 999)}";
        this.userId = userId;
        userPicture = "default";
        rank = Rank.Beginner;
        level = 0;
    }
}