using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Economy;
using Unity.Services.Economy.Model;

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

    public async void AddCurrencies(Reward reward)
    {
        int total = 0;
        switch (reward.currenciesType)
        {
            case CurrenciesType.Coin:
                coin += reward.amount;
                total = coin;
                break;
            case CurrenciesType.Gem:
                gem += reward.amount;
                total = gem;
                break;
            case CurrenciesType.Item:
                break;
            case CurrenciesType.Coins:
                coin += reward.amount;
                total = coin;
                break;
            case CurrenciesType.Gems:
                gem += reward.amount;
                total = gem;
                break;
        }

        await AddCurrenciesAsync(reward);
        GameManager.Instance.UpdateBalance(reward.currenciesType, total);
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

    public async Task<long> AddCurrenciesAsync(Reward reward)
    {
        string key = string.Empty;
        switch (reward.currenciesType)
        {
            case CurrenciesType.Coin:
                key = "COIN";
                break;
            case CurrenciesType.Gem:
                key = "GEM";
                break;
            case CurrenciesType.Item:
                break;
            case CurrenciesType.Coins:
                key = "COIN";
                break;
            case CurrenciesType.Gems:
                key = "GEM";
                break;
        }
        PlayerBalance newBalance = await EconomyService.Instance.PlayerBalances.IncrementBalanceAsync(key, reward.amount);
        return newBalance.Balance;
    }

    // Untuk mengurangi, pakai angka negatif atau method Decrement jika tersedia di versi SDK kamu
    public async Task<long> SpendCurrenciesAsync(Reward fee)
    {
        string key = string.Empty;
        switch (fee.currenciesType)
        {
            case CurrenciesType.Coin:
                key = "COIN";
                break;
            case CurrenciesType.Gem:
                key = "GEM";
                break;
            case CurrenciesType.Item:
                break;
            case CurrenciesType.Coins:
                key = "COIN";
                break;
            case CurrenciesType.Gems:
                key = "GEM";
                break;
        }
        PlayerBalance newBalance = await EconomyService.Instance.PlayerBalances.IncrementBalanceAsync(key, -fee.amount);
        return newBalance.Balance;
    }

    public async Task AddItemToInventory(string key)
    {
        await EconomyService.Instance.PlayerInventory.AddInventoryItemAsync(key);
    }
}
