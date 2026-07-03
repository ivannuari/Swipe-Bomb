using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Unity.Services.CloudSave;
using Unity.Services.CloudSave.Models.Data.Player;
using UnityEngine;

public class CloudSave 
{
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
}
