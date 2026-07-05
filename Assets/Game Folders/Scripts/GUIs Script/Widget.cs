using UnityEngine;

public class Widget : MonoBehaviour
{
    public WidgetName widgetName;

    protected virtual void Start()
    {

    }

    public virtual void CloseWidget()
    {
        gameObject.SetActive(false);
    }
}