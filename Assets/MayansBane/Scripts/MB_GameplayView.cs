using System.Collections.Generic;
using System.Linq;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

namespace MayansBane
{
    public sealed class MB_GameplayView : MonoBehaviour
    {
        public static readonly int s_RedCardIndex = 0;
        public static readonly int s_GreenCardIndex = 1;

        [SerializeField]
        private Image _imgSelectedCard;

        [SerializeField]
        private Text _txtSelectedCard;

        [SerializeField]
        private Text _txtDescription;

        [SerializeField]
        private int _addAtStart;

        [SerializeField]
        private MB_CardFanView _userCardsView;

        [SerializeField]
        private MB_ArrowView _arrowView;

        [SerializeField]
        private MB_CellCollectionView _cellCollectionView;

        [SerializeField]
        private MB_HistoryCollectionView _historyCollectionView;

        [SerializeField]
        private StaticCardsCollection _cardsCollection;

        private MB_GameTableService _service;

        private Vector2 _currentMousePosition;
        private PointerEventData _pointerEventData;

        private readonly List<RaycastResult> _results = new List<RaycastResult>();

        private MB_CardView _currentItem;
        private MB_CardView _selectedCard;

        private MB_CellItemView _cellUnderMouseCursor;

        private MB_CellCollectionModel _cellCollectionModel;
        private MB_HistoryCollectionModel _historyCollectionModel;

        private MB_AudioManager _audioManager;
        private MB_SoundCollection _soundCollection;

        private void Start()
        {
            _audioManager = FindFirstObjectByType<MB_AudioManager>();
            _soundCollection = FindFirstObjectByType<MB_SoundCollection>();

            PrimeTweenConfig.SetTweensCapacity(1000);

            _cardsCollection.Setup();

            _service = new MB_GameTableService(_cardsCollection);

            _pointerEventData = new PointerEventData(EventSystem.current);

            var userStarterCards = new List<MB_DynamicCard>();
            for (int i = 0; i < _addAtStart; i++)
            {
                var card = _service.AddCard();
                userStarterCards.Add(card);
            }
            _userCardsView.AddStarterCards(userStarterCards);

            _userCardsView.UpdateCards();

            UpdateSelection();

            UpdateArrowVisibility();

            _cellCollectionModel = new MB_CellCollectionModel
            {
                ItemModels = new MB_CellItemModel[_service.Cells.Count],
            };

            for (int i = 0; i < _cellCollectionModel.ItemModels.Length; i++)
            {
                var itemModel = new MB_CellItemModel { Index = i, IsHovering = false, };

                UpdateCellItemModel(itemModel);

                _cellCollectionModel.ItemModels[i] = itemModel;
            }

            _cellCollectionView.OnCellClicked += CellCollectionView_OnCellClicked;
            _cellCollectionView.OnCellMouseEnter += CellCollectionView_OnCellMouseEnter;
            _cellCollectionView.OnCellMouseExit += CellCollectionView_OnCellMouseExit;

            _cellCollectionView.Model = _cellCollectionModel;

            _historyCollectionModel = new MB_HistoryCollectionModel
            {
                ItemModels = new List<MB_HistoryItemModel>(),
            };

            _historyCollectionView.Model = _historyCollectionModel;

            _service.OnCardUsed += Service_OnCardUsed;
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

            _userCardsView.CurrentItem = _currentItem;

            _userCardsView.UpdateCards();

            _audioManager.PlayOneShot(_soundCollection.ShuffleCard);
        }

        private void UpdateSelection()
        {
            var active = _currentItem != null;

            _imgSelectedCard.gameObject.SetActive(active);
            _txtSelectedCard.gameObject.SetActive(active);
            _txtDescription.gameObject.SetActive(active);

            if (active)
            {
                var staticCard = _currentItem.ModelRef.DynamicCard.StaticCard;
                var staticCard_v2 = staticCard.GetComponent<MB_StaticCard>();

                _imgSelectedCard.sprite = staticCard_v2.Sprites[s_RedCardIndex];
                _txtSelectedCard.text = staticCard.Name;
                _txtDescription.text = staticCard.Id;
            }
        }

        private void AddCard(bool update = true)
        {
            var card = _service.AddCard();

            _userCardsView.AddCard(card);

            if (update)
            {
                _userCardsView.UpdateCards();
            }
        }

        private void SetSelectedCard(MB_CardView card)
        {
            _selectedCard = card;

            UpdateArrowVisibility();

            if (_selectedCard == null)
            {
                UpdateCellHoverState(false);
            }
        }

        private void UpdateArrowVisibility()
        {
            _arrowView.gameObject.SetActive(_selectedCard != null);
        }

        private void UpdateCells()
        {
            foreach (var model in _cellCollectionModel.ItemModels)
            {
                UpdateCellItemModel(model);

                model.SetChanged();
            }
        }

        private void UpdateCellItemModel(MB_CellItemModel model)
        {
            var cell = _service.Cells[model.Index];

            model.IconSprite =
                cell.Card != null
                    ? cell.Card.StaticCard.GetComponent<MB_StaticCard>().CellSprite
                    : null;
        }

        private void CellCollectionView_OnCellClicked(MB_CellItemView cell)
        {
            if (_selectedCard == null)
            {
                return;
            }

            var success = _service.UseCard(_selectedCard.ModelRef.DynamicCard.Guid, cell.Index);

            if (!success)
            {
                Debug.Log("`_service.UseCard` returned false");
            }

            UpdateCells();

            _userCardsView.UpdateCardIndices();

            SetCurrentInteraction(null);
            SetSelectedCard(null);

            _userCardsView.UpdateCards();
        }

        private void CellCollectionView_OnCellMouseEnter(MB_CellItemView cell)
        {
            if (_selectedCard != null)
            {
                _cellUnderMouseCursor = cell;

                UpdateCellHoverState(true);
            }
        }

        private void CellCollectionView_OnCellMouseExit(MB_CellItemView cell)
        {
            if (_cellUnderMouseCursor != null)
            {
                UpdateCellHoverState(false);

                _cellUnderMouseCursor = null;
            }
        }

        private void Service_OnCardUsed(MB_DynamicCard dynamicCard)
        {
            var cards = _userCardsView.Cards;

            var cardView = cards.Find(x => x.ModelRef.DynamicCard.Guid == dynamicCard.Guid);

            cards.Remove(cardView);

            Destroy(cardView.gameObject);

            UpdateHistory();

            _audioManager.PlayOneShot(_soundCollection.PlayCard);
        }

        private void UpdateCellHoverState(bool isHovering)
        {
            var itemModel = _cellCollectionModel.ItemModels[_cellUnderMouseCursor.Index];

            itemModel.IsHovering = isHovering;

            itemModel.SetChanged();
        }

        private void UpdateHistory()
        {
            var items = _service.History.TakeLast(_historyCollectionView.MaxCount).ToArray();

            _historyCollectionModel.ItemModels.Clear();

            for (int i = 0; i < items.Length; i++)
            {
                var sprite = items[i].Card.StaticCard.GetComponent<MB_StaticCard>().CellSprite;

                _historyCollectionModel.ItemModels.Add(
                    new MB_HistoryItemModel { IconSprite = sprite }
                );
            }

            _historyCollectionModel.ItemModels.Reverse();

            _historyCollectionModel.SetChanged();
        }
    }
}
