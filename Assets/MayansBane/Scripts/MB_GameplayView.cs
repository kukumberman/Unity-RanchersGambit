using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Splines;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

namespace MayansBane
{
    public sealed class MB_GameplayView : MonoBehaviour
    {
        [SerializeField]
        private Image _imgSelectedCard;

        [SerializeField]
        private Text _txtDescription;

        [SerializeField]
        private SplineContainer _splineContainer;

        [SerializeField]
        private Transform _cardsParent;

        [SerializeField]
        private MB_CardView _cardPrefab;

        [SerializeField]
        private int _addAtStart;

        [SerializeField]
        private int _maxHandSize;

        [SerializeField]
        private float _cardHoverSpacingOffset;

        [SerializeField]
        private AnimationCurve _curve;

        [SerializeField]
        private MB_ArrowView _arrowView;

        [SerializeField]
        private StaticCardsCollection _cardsCollection;

        private List<MB_CardView> _cards = new();

        private Camera _camera;
        private Vector2 _currentMousePosition;
        private PointerEventData _pointerEventData;

        private readonly List<RaycastResult> _results = new List<RaycastResult>();

        private MB_CardView _currentItem;
        private MB_CardView _selectedCard;

        private void Start()
        {
            PrimeTweenConfig.SetTweensCapacity(1000);

            _camera = Camera.main;

            _cardsCollection.Setup();

            _pointerEventData = new PointerEventData(EventSystem.current);

            _cardsParent.DestroyChildrens();

            for (int i = 0; i < _addAtStart; i++)
            {
                AddCard(false);
            }

            UpdateCards();

            UpdateSelection();

            UpdateArrowVisibility();
        }

        private void Update()
        {
            if (Keyboard.current[Key.Z].wasPressedThisFrame)
            {
                AddCard();
            }

            var position = Mouse.current.position.value;

            var distance = Vector2.Distance(position, _currentMousePosition);

            if (distance > 1f && _selectedCard == null)
            {
                _currentMousePosition = position;
                HandleRaycast();
            }

            HandleCardSelection();

            HandleArrow();
        }

        private void HandleCardSelection()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (_currentItem != null && _selectedCard == null)
                {
                    SetSelectedCard(_currentItem);
                }
                else if (_selectedCard != null)
                {
                    Debug.Log("todo: click over cell");

                    _cards.RemoveAt(_selectedCard.Index);
                    Destroy(_selectedCard.gameObject);

                    UpdateCardIndices();

                    SetCurrentInteraction(null);
                    SetSelectedCard(null);

                    UpdateCards();
                }
            }
            else if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                if (_selectedCard != null)
                {
                    SetSelectedCard(null);
                }
            }
        }

        private void HandleArrow()
        {
            if (_selectedCard != null)
            {
                var from = _selectedCard.ArrowStartPosition;
                var to = Mouse.current.position.value;
                _arrowView.HandleUpdate(from, to);
            }
        }

        private void HandleRaycast()
        {
            _pointerEventData.position = _currentMousePosition;

            EventSystem.current.RaycastAll(_pointerEventData, _results);

            MB_CardView component = null;

            foreach (RaycastResult result in _results)
            {
                if (IsCardView(result, out var temp))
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

        private bool IsCardView(RaycastResult result, out MB_CardView cardView)
        {
            if (result.gameObject.TryGetComponent(out cardView))
            {
                return true;
            }

            cardView = result.gameObject.GetComponentInParent<MB_CardView>();

            return cardView != null;
        }

        private void SetCurrentInteraction(MB_CardView item)
        {
            if (_currentItem == null && item != null)
            {
                _currentItem = item;
                OnEnter(_currentItem);

                SelectionChanged();
            }
            else if (_currentItem != null && item == null)
            {
                OnExit(_currentItem);
                _currentItem = null;

                SelectionChanged();
            }
            else if (_currentItem != null && item != null && _currentItem != item)
            {
                OnExit(_currentItem);
                _currentItem = item;
                OnEnter(_currentItem);

                SelectionChanged();
            }
        }

        private void OnEnter(MB_CardView item)
        {
            item.ModelRef.IsHovering = true;
            item.OnPointerEnter();
        }

        private void OnExit(MB_CardView item)
        {
            item.ModelRef.IsHovering = false;
            item.OnPointerExit();
        }

        private void SelectionChanged()
        {
            UpdateSelection();

            UpdateCards();
        }

        private void UpdateSelection()
        {
            var active = _currentItem != null;

            _imgSelectedCard.gameObject.SetActive(active);
            _txtDescription.gameObject.SetActive(active);

            if (active)
            {
                var staticCard = _currentItem.ModelRef.StaticCard;

                _imgSelectedCard.sprite = staticCard.Sprite;
                _txtDescription.text = staticCard.Id;
            }
        }

        private void AddCard(bool update = true)
        {
            var randomIndex = _cards.Count % _cardsCollection.AllCards.Count;
            var staticCard = _cardsCollection.AllCards[randomIndex];

            var item = Instantiate(_cardPrefab, _cardsParent);
            item.Model = new MB_CardViewModel
            {
                Index = _cards.Count,
                Sprite = staticCard.Sprite,
                StaticCard = staticCard,
            };

            _cards.Add(item);

            if (update)
            {
                UpdateCards();
            }
        }

        private void UpdateCardIndices()
        {
            for (int i = 0; i < _cards.Count; i++)
            {
                var card = _cards[i];
                card.ModelRef.Index = i;
            }
        }

        private void UpdateCards()
        {
            var childCount = _cards.Count;
            var cardSpacing = 1f / _maxHandSize;
            var firstCardPosition = 0.5f - (childCount - 1) * cardSpacing * 0.5f;

            var hoverIndex = _currentItem != null ? _currentItem.ModelRef.Index : -1;

            var isHovering = hoverIndex != -1;

            var epsilon = 0.1f;

            if (isHovering)
            {
                epsilon = 0.01f;
            }

            var min = epsilon;
            var max = 1f - epsilon;

            for (int i = 0; i < childCount; i++)
            {
                var time = firstCardPosition + i * cardSpacing;

                if (childCount > _maxHandSize)
                {
                    time = (float)i / (childCount - 1);
                }

                if (isHovering)
                {
                    if (hoverIndex != i)
                    {
                        var diff = Mathf.Abs(hoverIndex - i);
                        var diff01 = (float)diff / _cards.Count;

                        var offsetMultiplier = _curve.Evaluate(diff01);

                        var offset = _cardHoverSpacingOffset * offsetMultiplier;

                        if (i > hoverIndex)
                        {
                            time += offset;
                        }
                        else
                        {
                            time -= offset;
                        }
                    }
                }

                time = Mathf.Lerp(min, max, time);

                var card = _cards[i];

                card.ModelRef.Spline = EvaluateSpline(time);

                card.MoveOnSpline();
            }
        }

        private MB_CardViewModel.SplineTransform EvaluateSpline(float time)
        {
            var position = _splineContainer.EvaluatePosition(time);
            position = _camera.WorldToScreenPoint(position);

            var tangent = _splineContainer.EvaluateTangent(time);

            var rotation = Quaternion.LookRotation(
                Vector3.forward,
                Vector3.Cross(Vector3.forward, tangent).normalized
            );

            return new MB_CardViewModel.SplineTransform
            {
                Position = position,
                Rotation = rotation
            };
        }

        private void SetSelectedCard(MB_CardView card)
        {
            _selectedCard = card;

            UpdateArrowVisibility();
        }

        private void UpdateArrowVisibility()
        {
            _arrowView.gameObject.SetActive(_selectedCard != null);
        }
    }
}
