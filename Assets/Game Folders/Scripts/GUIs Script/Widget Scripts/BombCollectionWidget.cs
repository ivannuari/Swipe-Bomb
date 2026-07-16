using UnityEngine;
using UnityEngine.UI;

public class BombCollectionWidget : Widget
{
    [SerializeField] private Button closeButton;

    protected override void Start()
    {
        base.Start();
        closeButton.onClick.AddListener(CloseWidget);
    }
}
