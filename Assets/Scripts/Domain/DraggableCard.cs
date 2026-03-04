using UnityEngine;
using UnityEngine.EventSystems;

public sealed class DraggableCard : MonoBehaviour
{
    public CollectionType Collection { get; set; }

    public void Setup()
    {
        var manager = FindAnyObjectByType<DraggableCardManager>();

        var eventTrigger = gameObject.AddComponent<EventTrigger>();

        var entryBeginDrag = new EventTrigger.Entry();
        entryBeginDrag.eventID = EventTriggerType.BeginDrag;
        entryBeginDrag.callback.AddListener(manager.BeginDrag);

        var entryEndDrag = new EventTrigger.Entry();
        entryEndDrag.eventID = EventTriggerType.EndDrag;
        entryEndDrag.callback.AddListener(manager.EndDrag);

        eventTrigger.triggers.Add(entryBeginDrag);
        eventTrigger.triggers.Add(entryEndDrag);
    }

    public enum CollectionType
    {
        Inventory,
        Producable,
        Farm,
    }
}
