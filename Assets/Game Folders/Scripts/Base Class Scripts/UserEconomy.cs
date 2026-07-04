using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Economy;
using Unity.Services.Economy.Model;
using UnityEngine;

[System.Serializable]
public class UserEconomy
{
    public int coin;
    public int gem;

    public async void ConfigureEconomy()
    {
        await EconomyService.Instance.Configuration.SyncConfigurationAsync();

        var _ls = await GetAllBalances();
        foreach ( var s in _ls)
        {
            if(s.CurrencyId == "COIN") { AddCurrencies(CurrenciesType.Coin, (int)s.Balance); }
            if(s.CurrencyId == "GEM") { AddCurrencies(CurrenciesType.Gem, (int)s.Balance); }
        }
    }

    public void AddCurrencies(CurrenciesType tipe, int amount)
    {
        switch (tipe)
        {
            case CurrenciesType.Coin:
                coin += amount;
                GameManager.Instance.UpdateBalance(tipe, coin);
                break;
            case CurrenciesType.Gem:
                gem += amount;
                GameManager.Instance.UpdateBalance(tipe, gem);
                break;
        }

    }

    public async Task<List<PlayerBalance>> GetAllBalances()
    {
        var options = new GetBalancesOptions { ItemsPerFetch = 20 };
        var result = await EconomyService.Instance.PlayerBalances.GetBalancesAsync(options);

        return result.Balances; // List<PlayerBalance>
    }

    public async Task<long> AddGold(int amount)
    {
        PlayerBalance newBalance = await EconomyService.Instance.PlayerBalances.IncrementBalanceAsync("COIN", amount);
        return newBalance.Balance;
    }

    // Untuk mengurangi, pakai angka negatif atau method Decrement jika tersedia di versi SDK kamu
    public async Task<long> SpendGold(int amount)
    {
        PlayerBalance newBalance = await EconomyService.Instance.PlayerBalances.IncrementBalanceAsync("COIN", -amount);
        return newBalance.Balance;
    }

    public async Task AddItemToInventory(string key)
    {
        await EconomyService.Instance.PlayerInventory.AddInventoryItemAsync(key);
    }
}
