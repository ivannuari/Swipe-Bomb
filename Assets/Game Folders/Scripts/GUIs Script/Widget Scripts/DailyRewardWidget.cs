using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Unity.Services.CloudSave;
using UnityEngine;
using UnityEngine.UI;

public class DailyRewardWidget : Widget
{
    private class DailyRewardData
    {
        public DateTime LastClaim;
        public int Streak;
    }

    [Serializable]
    public class DailyRewardProperties
    {
        public DailyRewardCard card;
        public Reward[] allRewards;
    }

    [SerializeField] private Button closeButton;

    [SerializeField] private RewardDayStatus[] allStatus;
    [SerializeField] private DailyRewardProperties[] allProperties;

    public const string DAILY_REWARD = "daily_reward";

    protected override async void Start()
    {
        base.Start();

        closeButton.onClick.AddListener(() => CloseWidget());

        var _loadData = await GetRewardCycleStatus();
        allStatus = _loadData.ToArray();

        RefreshRewardUI();
    }

    public async void RefreshRewardUI()
    {
        var statuses = await GetRewardCycleStatus(7);

        for (int i = 0; i < statuses.Count; i++)
        {
            DailyRewardCard _card = allProperties[i].card; // referensi ke UI slot hari ke-i
            _card.SetupCard(allProperties[i].allRewards);
            switch (statuses[i])
            {
                case RewardDayStatus.Claimed:
                    _card.SetClaimed();       // icon centang, warna redup
                    break;
                case RewardDayStatus.Claimable:
                    _card.SetClaimable();     // highlight, animasi "tap to claim"
                    _card.GetButton().onClick.AddListener(async () =>
                    {
                        int reward = await ClaimReward();
                        _card.ClaimReward();
                        if (reward > 0) RefreshRewardUI(); // refresh setelah klaim
                    });
                    break;
                case RewardDayStatus.Locked:
                    _card.SetLocked();        // icon gembok, abu-abu
                    break;
            }
        }
    }

    private async Task<DailyRewardData> LoadDailyRewardData()
    {
        var data = await CloudSaveService.Instance.Data.Player.LoadAsync(new HashSet<string> { DAILY_REWARD });

        if (data.TryGetValue(DAILY_REWARD, out var item))
        {
            var saved = item.Value.GetAs<Dictionary<string, object>>();
            return new DailyRewardData
            {
                LastClaim = DateTime.Parse(saved["lastClaim"].ToString()).ToUniversalTime(),
                Streak = Convert.ToInt32(saved["streak"])
            };
        }

        return new DailyRewardData { LastClaim = DateTime.MinValue, Streak = 0 };
    }

    public async Task<List<RewardDayStatus>> GetRewardCycleStatus(int cycleLength = 7)
    {
        var savedData = await LoadDailyRewardData();
        var now = DateTime.UtcNow;
        var result = new List<RewardDayStatus>();

        bool neverClaimed = savedData.LastClaim == DateTime.MinValue;
        bool claimedToday = !neverClaimed && savedData.LastClaim.Date == now.Date;
        double hoursSinceLastClaim = neverClaimed ? double.MaxValue : (now - savedData.LastClaim).TotalHours;
        bool streakBroken = !neverClaimed && !claimedToday && hoursSinceLastClaim >= 48;

        // "claimedUpTo" = jumlah hari yang statusnya SUDAH diklaim di siklus ini
        int claimedUpTo = streakBroken ? 0 : savedData.Streak;

        // Kalau belum klaim hari ini DAN streak belum putus -> hari berikutnya bisa diklaim
        int claimableDay = (claimedToday) ? -1 : claimedUpTo + 1;

        for (int day = 1; day <= cycleLength; day++)
        {
            if (day <= claimedUpTo)
                result.Add(RewardDayStatus.Claimed);
            else if (day == claimableDay)
                result.Add(RewardDayStatus.Claimable);
            else
                result.Add(RewardDayStatus.Locked);
        }

        return result;
    }

    public async Task<int> ClaimReward()
    {
        var savedData = await LoadDailyRewardData();
        var now = DateTime.UtcNow;

        if (savedData.LastClaim.Date == now.Date)
        {
            Debug.Log("Sudah klaim hari ini");
            return -1;
        }

        int streak = (now - savedData.LastClaim).TotalHours < 48 ? savedData.Streak + 1 : 1;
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