using UnityEngine;

public class Widget : MonoBehaviour
{
    public WidgetName widgetName;

    protected virtual void Start()
    {

    }

    public void SetupWidget(object T)
    {

    }

    public virtual void CloseWidget()
    {
        gameObject.SetActive(false);
    }
}