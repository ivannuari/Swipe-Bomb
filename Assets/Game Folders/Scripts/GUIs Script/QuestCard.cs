using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestCard : MonoBehaviour
{
    [SerializeField] private TMP_Text questNameText;
    [SerializeField] private Slider questSlider;
    [SerializeField] private TMP_Text progressText; // "0/50" - tambahan
    [SerializeField] private Button claimButton;
    [SerializeField] private ItemFrame itemPanel;
    [SerializeField] private TMP_Text claimButtonText; // "Claim" / "Go" - opsional

    private QuestData questData;

    public void Setup(QuestData data)
    {
        questData = data;

        questNameText.text = data.description;
        questSlider.maxValue = data.targetAmount;
        questSlider.value = data.currentAmount;

        if (progressText != null)
            progressText.text = $"{data.currentAmount}/{data.targetAmount}";

        itemPanel.SetupCard(data.reward); // sesuaikan dengan API ItemFrame kamu

        RefreshButtonState();

        claimButton.onClick.RemoveAllListeners();
        claimButton.onClick.AddListener(OnClaimClicked);
    }

    private void RefreshButtonState()
    {
        if (questData.isClaimed)
        {
            claimButton.interactable = false;
            if (claimButtonText != null) claimButtonText.text = "Claimed";
        }
        else if (questData.IsCompleted)
        {
            claimButton.interactable = true;
            if (claimButtonText != null) claimButtonText.text = "Claim";
        }
        else
        {
            claimButton.interactable = false;
            if (claimButtonText != null) claimButtonText.text = "In Progress";
        }
    }

    private async void OnClaimClicked()
    {
        claimButton.interactable = false; // cegah double click

        bool success = await GameManager.Instance.GetQuest().ClaimQuest(questData.questId);
        if (!success)
        {
            RefreshButtonState(); // rollback kalau gagal
        }
        // Kalau sukses, QuestPage akan re-render semua card lewat OnQuestDataChanged
    }
}