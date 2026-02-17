using UnityEngine;
using UnityEngine.UI;

public abstract class DropCardReceiver : MonoBehaviour
{
    public virtual void HighlightOutline(bool active)
    {
        if (gameObject.TryGetComponent<Image>(out var image))
        {
            image.color = active ? Color.green : Color.white;
        }
    }
}
