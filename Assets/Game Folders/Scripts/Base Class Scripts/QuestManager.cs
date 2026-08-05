using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.Services.CloudSave;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    [SerializeField] private QuestSO questDatabase;
    [SerializeField] private int questPerDay = 5;
    [SerializeField] private Reward specialDailyReward; // reward "Complete All Quest"

    private const string QUEST_SAVE_KEY = "daily_quest_data";

    public DailyQuestSaveData CurrentData { get; private set; }

    public event Action OnQuestDataChanged; // subscribe di UI untuk refresh tampilan

    public async Task InitializeQuests()
    {
        var loaded = await LoadQuestData();
        string todayKey = GetTodayKey();

        if (loaded == null || loaded.dateKey != todayKey)
        {
            // Hari baru / belum pernah main -> generate quest baru
            CurrentData = GenerateNewDailyQuests(todayKey);
            await SaveQuestData();
        }
        else
        {
            CurrentData = loaded;
        }

        OnQuestDataChanged?.Invoke();
    }

    private string GetTodayKey() => DateTime.UtcNow.ToString("yyyy-MM-dd");

    // Waktu reset berikutnya (untuk countdown UI), jam 00:00 UTC besok
    public DateTime GetNextResetTimeUtc()
    {
        return DateTime.UtcNow.Date.AddDays(1);
    }

    // ---------- GENERATE QUEST BARU ----------
    private DailyQuestSaveData GenerateNewDailyQuests(string todayKey)
    {
        var data = new DailyQuestSaveData
        {
            dateKey = todayKey,
            specialRewardClaimed = false,
            quests = new List<QuestData>()
        };

        var pool = questDatabase.allQuestTemplates.ToList();
        var rng = new System.Random();

        int count = Mathf.Min(questPerDay, pool.Count);
        var selected = pool.OrderBy(_ => rng.Next()).Take(count);

        foreach (var template in selected)
        {
            data.quests.Add(new QuestData
            {
                questId = template.questId,
                description = template.description,
                questType = template.questType,
                targetAmount = UnityEngine.Random.Range(template.minTarget, template.maxTarget + 1),
                currentAmount = 0,
                isClaimed = false,
                reward = template.reward
            });
        }

        return data;
    }

    // ---------- UPDATE PROGRESS ----------
    // Panggil ini dari sistem lain, misal saat monster mati:
    // QuestManager.Instance.AddProgress(QuestType.KillMonster, 1);
    public async void AddProgress(QuestType type, int amount)
    {
        if (CurrentData == null) return;

        bool changed = false;
        foreach (var quest in CurrentData.quests)
        {
            if (quest.questType == type && !quest.IsCompleted)
            {
                quest.currentAmount = Mathf.Min(quest.currentAmount + amount, quest.targetAmount);
                changed = true;
            }
        }

        if (changed)
        {
            await SaveQuestData();
            OnQuestDataChanged?.Invoke();
        }
    }

    // ---------- CLAIM QUEST INDIVIDUAL ----------
    public async Task<bool> ClaimQuest(string questId)
    {
        var quest = CurrentData.quests.FirstOrDefault(q => q.questId == questId);
        if (quest == null || !quest.IsCompleted || quest.isClaimed)
            return false;

        quest.isClaimed = true;

        //GameManager.Instance.GetUserEconomy().AddListReward(new List<Reward> { quest.reward });
        //GameManager.Instance.ShowWidget(WidgetName.GetItem, new List<Reward> { quest.reward });

        await SaveQuestData();
        OnQuestDataChanged?.Invoke();
        return true;
    }

    // ---------- CLAIM SPECIAL REWARD (5/5) ----------
    public int GetCompletedQuestCount() => CurrentData.quests.Count(q => q.IsCompleted);
    public int GetTotalQuestCount() => CurrentData.quests.Count;
    public bool IsAllQuestCompleted() => CurrentData.quests.All(q => q.IsCompleted);

    public async Task<bool> ClaimSpecialReward()
    {
        if (CurrentData.specialRewardClaimed) return false;
        if (!IsAllQuestCompleted()) return false;

        CurrentData.specialRewardClaimed = true;

        //GameManager.Instance.GetUserEconomy().AddListReward(new List<Reward> { specialDailyReward });
        //GameManager.Instance.ShowWidget(WidgetName.GetItem, new List<Reward> { specialDailyReward });

        await SaveQuestData();
        OnQuestDataChanged?.Invoke();
        return true;
    }

    // ---------- CLOUD SAVE ----------
    private async Task SaveQuestData()
    {
        try
        {
            var dataToSave = new Dictionary<string, object> { { QUEST_SAVE_KEY, CurrentData } };
            await CloudSaveService.Instance.Data.Player.SaveAsync(dataToSave);
        }
        catch (Exception e)
        {
            Debug.LogError($"Gagal menyimpan quest data: {e.Message}");
        }
    }

    private async Task<DailyQuestSaveData> LoadQuestData()
    {
        try
        {
            var result = await CloudSaveService.Instance.Data.Player.LoadAsync(
                new HashSet<string> { QUEST_SAVE_KEY });

            if (result.TryGetValue(QUEST_SAVE_KEY, out var item))
            {
                return item.Value.GetAs<DailyQuestSaveData>();
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Gagal load quest data: {e.Message}");
        }

        return null;
    }
}