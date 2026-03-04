using System.Collections.Generic;
using System.Text;
using Injection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class DraggableCardManager : MonoBehaviour
{
    [SerializeField]
    private Transform _overlayParent;

    [SerializeField]
    private Text _debugText;

    private bool _isDragging = false;
    private GameObject _draggableObject;
    private Vector3 _offset;
    private Vector3 _originalPosition;
    private Transform _originalParent;
    private int _originalChildIndex;

    private Vector2 _currentMousePosition;

    private PointerEventData _pointerEventData;
    private readonly List<RaycastResult> _results = new List<RaycastResult>();

    private DropCardReceiver _currentItem;

    private Canvas _canvas;
    private Camera _camera;

    private StringBuilder _sb = new StringBuilder(256);

    private void Awake()
    {
        _canvas = GetComponentInParent<Canvas>();
        _camera = _canvas.worldCamera;

        if (_canvas.renderMode == RenderMode.WorldSpace && _camera == null)
        {
            Debug.LogError("Camera is required when RenderMode is WorldSpace");
        }
    }

    private void Update()
    {
        if (_isDragging)
        {
            var position = Mouse.current.position.value;
            var worldPosition = ScreenToWorld(position) + _offset;
            _draggableObject.transform.position = worldPosition;

            var distance = Vector2.Distance(position, _currentMousePosition);

            if (distance > 1f)
            {
                _currentMousePosition = position;
                HandleRaycast();
            }
        }
    }

    private void HandleRaycast()
    {
        _pointerEventData.position = _currentMousePosition;

        EventSystem.current.RaycastAll(_pointerEventData, _results);

        DropCardReceiver component = null;

        if (_debugText != null && _debugText.enabled)
        {
            StringifyDebugText();

            var text = _sb.ToString();
            _sb.Clear();
            _debugText.text = text;
        }

        foreach (RaycastResult result in _results)
        {
            if (result.gameObject.TryGetComponent<DropCardReceiver>(out var temp))
            {
                if (temp.enabled)
                {
                    component = temp;
                    break;
                }
            }
        }

        SetCurrentInteraction(component);
    }

    private void SetCurrentInteraction(DropCardReceiver item)
    {
        if (_currentItem == null && item != null)
        {
            _currentItem = item;
            OnEnter(_currentItem);
        }
        else if (_currentItem != null && item == null)
        {
            OnExit(_currentItem);
            _currentItem = null;
        }
        else if (_currentItem != null && item != null && _currentItem != item)
        {
            OnExit(_currentItem);
            _currentItem = item;
            OnEnter(_currentItem);
        }
    }

    private void OnEnter(DropCardReceiver item)
    {
        item.HighlightOutline(true);
    }

    private void OnExit(DropCardReceiver item)
    {
        item.HighlightOutline(false);
    }

    public void BeginDrag(BaseEventData data)
    {
        if (_isDragging)
        {
            throw new System.Exception("this should never happen");
        }

        var evt = (data as ExtendedPointerEventData);

        _isDragging = true;
        _draggableObject = evt.pointerDrag;
        _originalPosition = _draggableObject.transform.position;
        _originalParent = _draggableObject.transform.parent;
        _originalChildIndex = _draggableObject.transform.GetSiblingIndex();
        _draggableObject.transform.SetParent(_overlayParent);

        var cursorWorldPosition = ScreenToWorld(evt.position);
        _offset = _draggableObject.transform.position - cursorWorldPosition;

        _currentMousePosition = evt.position;

        _pointerEventData = new PointerEventData(EventSystem.current);
    }

    public void EndDrag(BaseEventData _)
    {
        if (_currentItem != null)
        {
            _currentItem.HighlightOutline(false);

            var service = Context.Current.Get<GameTableService>();

            var id = _draggableObject.GetComponent<CardViewUGUI>().Guid;

            if (_currentItem is DropToSell)
            {
                var success = service.SellProducableCard(id);

                if (!success)
                {
                    RestorePosition();
                }
                else
                {
                    Destroy(_draggableObject);
                }
            }
            else if (_currentItem is DropToFarm dropToFarm)
            {
                var success = service.MoveCardToFarm(id, dropToFarm.SlotIndex);

                if (!success)
                {
                    RestorePosition();
                }
                else
                {
                    Destroy(_draggableObject);
                }
            }
        }
        else
        {
            RestorePosition();
        }

        _isDragging = false;
        _draggableObject = null;
    }

    private void RestorePosition()
    {
        _draggableObject.transform.SetParent(_originalParent);
        _draggableObject.transform.SetSiblingIndex(_originalChildIndex);
        _draggableObject.transform.position = _originalPosition;
    }

    private Vector3 ScreenToWorld(Vector3 screenPosition)
    {
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            _canvas.transform as RectTransform,
            screenPosition,
            _camera,
            out var worldPoint
        );

        return worldPoint;
    }

    private void StringifyDebugText()
    {
        _sb.AppendLine($"{_results.Count}");

        for (int i = 0; i < _results.Count; i++)
        {
            _sb.AppendLine($"{i}: {_results[i].gameObject.name}");
        }
    }
}
