using UnityEngine;

[CreateAssetMenu(fileName = "QuestDatabase", menuName = "Game/Quest Database")]
public class QuestSO : ScriptableObject
{
    public QuestTemplate[] allQuestTemplates;
}

[System.Serializable]
public class QuestTemplate
{
    public string questId;
    public string description;
    public QuestType questType;
    public int minTarget;
    public int maxTarget;
    public Reward reward;
}