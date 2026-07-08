using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Unity.Services.CloudSave;
using Unity.Services.CloudSave.Models.Data.Player;
using UnityEngine;

public class CloudSave 
{
    private const string DAILY_REWARD = "daily_login_data";

    public static async Task SavePublicData(string key, object item)
    {
        try
        {
            var dataToSave = new Dictionary<string, object>()
            {
                { key,item }
            };
            await CloudSaveService.Instance.Data.Player.SaveAsync(dataToSave, new(new PublicWriteAccessClassOptions()));
        }
        catch (Exception e)
        {
            Debug.LogError($"EXCEPTION. cause: {e.Message}");
        }
    }

    public static async Task<T> LoadPublicData<T>(string fileName)
    {
        try
        {
            var cloudSaveData = await CloudSaveService.Instance.Data.Player.LoadAllAsync(new LoadAllOptions(new PublicReadAccessClassOptions()));
            if (cloudSaveData.ContainsKey(fileName))
            {
                T res = cloudSaveData[fileName].Value.GetAs<T>();
                return res;
            }
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }

        return default(T);
    }

    public async Task<int> ClaimReward()
    {
        var data = await CloudSaveService.Instance.Data.Player.LoadAsync(new HashSet<string> { DAILY_REWARD });

        DateTime lastClaim = DateTime.MinValue;
        int streak = 0;

        if (data.TryGetValue(DAILY_REWARD, out var item))
        {
            var saved = item.Value.GetAs<Dictionary<string, object>>();
            lastClaim = DateTime.Parse(saved["lastClaim"].ToString());
            streak = Convert.ToInt32(saved["streak"]);
        }

        var now = DateTime.UtcNow;
        if (lastClaim.Date == now.Date)
        {
            Debug.Log("Sudah klaim hari ini");
            return -1; // sudah klaim
        }

        streak = (now - lastClaim).TotalHours < 48 ? streak + 1 : 1;
        int[] rewardTable = { 50, 100, 150, 200, 250, 300, 500 };
        int reward = rewardTable[Mathf.Min(streak - 1, rewardTable.Length - 1)];

        var newData = new Dictionary<string, object>
        {
            { DAILY_REWARD, new Dictionary<string, object> {
                { "lastClaim", now.ToString("o") },
                { "streak", streak }
            }}
        };
        await CloudSaveService.Instance.Data.Player.SaveAsync(newData);

        return reward;
    }
}
