using UnityEngine;

[CreateAssetMenu(fileName = "New Stage", menuName = "New/Stage")]
public class StageSO : ScriptableObject
{
    public string stageName;
    public GameObject stageObject;

    public bool isLocked;
}
