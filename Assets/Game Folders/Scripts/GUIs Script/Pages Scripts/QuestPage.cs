using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.UI;

public class QuestPage : Page
{
    [SerializeField] private TMP_Text QuestTitleText;
    [SerializeField] private TMP_Text DailyCountdownText;
    [SerializeField] private TMP_Text QuestCountText;
    [SerializeField] private Slider questSlider;

    [SerializeField] private QuestCard questCardPrefab;
    [SerializeField] private Transform questContent;

    [Header("Special Reward Panel")]
    [SerializeField] private Button claimSpecialButton;
    [SerializeField] private GameObject specialClaimedOverlay; // tampil kalau sudah diklaim

    private readonly List<QuestCard> spawnedCards = new();
    private bool isCountingDown;
    private DateTime resetTimeUtc;

    private void OnEnable()
    {
        GameManager.Instance.GetQuest().OnQuestDataChanged += RefreshUI;
        claimSpecialButton.onClick.AddListener(OnClaimSpecialClicked);
        InitPage();
    }

    private void OnDisable()
    {
        GameManager.Instance.GetQuest().OnQuestDataChanged -= RefreshUI;
        claimSpecialButton.onClick.RemoveListener(OnClaimSpecialClicked);
    }

    private async void InitPage()
    {
        var _quest = GameManager.Instance.GetQuest();
        await _quest.InitializeQuests();
        resetTimeUtc = _quest.GetNextResetTimeUtc();
        isCountingDown = true;
    }

    private void Update()
    {
        if (!isCountingDown) return;

        TimeSpan remaining = resetTimeUtc - DateTime.UtcNow;
        if (remaining.TotalSeconds <= 0)
        {
            isCountingDown = false;
            DailyCountdownText.text = "00h 00m";
            // Quest sudah expired, reload di halaman berikutnya (saat page dibuka lagi)
            return;
        }

        DailyCountdownText.text = $"{remaining.Hours:00}h {remaining.Minutes:00}m";
    }

    private void RefreshUI()
    {
        QuestManager _quest = GameManager.Instance.GetQuest();
        var data = _quest.CurrentData;

        // Bersihkan card lama
        foreach (var card in spawnedCards)
        {
            Destroy(card.gameObject);
        }
        spawnedCards.Clear();

        foreach (Transform t in questContent)
        {
            Destroy(t.gameObject);
        }

        // Spawn card sesuai quest hari ini
        foreach (var quest in data.quests)
        {
            var card = Instantiate(questCardPrefab, questContent);
            card.Setup(quest);
            spawnedCards.Add(card);
        }

        // Update progress "Complete All Quest" (X/5)
        int completed = _quest.GetCompletedQuestCount();
        int total = _quest.GetTotalQuestCount();

        QuestCountText.text = $"{completed}/{total}";
        questSlider.maxValue = total;
        questSlider.value = completed;

        // Update state tombol special reward
        bool allCompleted = _quest.IsAllQuestCompleted();
        bool alreadyClaimed = data.specialRewardClaimed;

        claimSpecialButton.gameObject.SetActive(!alreadyClaimed);
        claimSpecialButton.interactable = allCompleted && !alreadyClaimed;

        if (specialClaimedOverlay != null)
            specialClaimedOverlay.SetActive(alreadyClaimed);
    }

    private async void OnClaimSpecialClicked()
    {
        claimSpecialButton.interactable = false;
        bool success = await GameManager.Instance.GetQuest().ClaimSpecialReward();

        if (!success)
        {
            claimSpecialButton.interactable = true;
        }
        // Kalau sukses, RefreshUI() otomatis terpanggil via event
    }
}






[Serializable]
public class QuestData
{
    public string questId;          // unique id, misal "kill_50_monster"
    public string description;      // "Kill 50 Monsters!"
    public QuestType questType;     // dipakai untuk matching event progress
    public int targetAmount;        // 50
    public int currentAmount;       // progress saat ini
    public bool isClaimed;
    public Reward reward;           // reward per quest (misal 500 coin)

    public bool IsCompleted => currentAmount >= targetAmount;
}


[Serializable]
public class DailyQuestSaveData
{
    public string dateKey;                  // "yyyy-MM-dd" berdasarkan UTC
    public List<QuestData> quests = new();
    public bool specialRewardClaimed;
}
