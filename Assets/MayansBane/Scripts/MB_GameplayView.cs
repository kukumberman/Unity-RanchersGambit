using System.Collections.Generic;
using System.Linq;
using Injection;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace MayansBane
{
    public sealed class MB_GameplayView : MonoBehaviour
    {
        [SerializeField]
        private MB_CardSelectionView _cardSelectionView;

        [SerializeField]
        private MB_CardFanView _userCardsView;

        [SerializeField]
        private MB_CardFanView _enemyCardsView;

        [SerializeField]
        private MB_ArrowView _arrowView;

        [SerializeField]
        private MB_CellCollectionView _cellCollectionView;

        [SerializeField]
        private MB_HistoryCollectionView _historyCollectionView;

        [SerializeField]
        private MB_PlayerTitleView _playerTitle;

        [SerializeField]
        private MB_PlayerTitleView _enemyTitle;

        [SerializeField]
        private MB_TimerView _timerView;

        [SerializeField]
        private MB_GameTableService.Config _config;

        public MB_CardView.TweenSettings _cardTweenSettings;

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

        private bool _isPlayerUsedCard = false;

        private MB_AudioManager _audioManager;
        private MB_SoundCollection _soundCollection;
        private MB_ColorDefinitions _colorDefs;

        private void Start()
        {
            _audioManager = FindFirstObjectByType<MB_AudioManager>();
            _soundCollection = FindFirstObjectByType<MB_SoundCollection>();
            _colorDefs = FindFirstObjectByType<MB_ColorDefinitions>();

            var gameView = Context.Current.Get<MB_GameView>();

            _cardsCollection = gameView.StaticCardsCollection;
            _userCardsView.Init(gameView.SplinePlayerCards);
            _enemyCardsView.Init(gameView.SplineEnemyCards);

            PrimeTweenConfig.SetTweensCapacity(1000);
            PrimeTweenConfig.warnEndValueEqualsCurrent = false;

            _cardsCollection.Setup();

            _service = new MB_GameTableService(_cardsCollection, _config);

            _service.GetActor(MB_ActorType.Player).Name = _colorDefs.Player.Name;
            _service.GetActor(MB_ActorType.Enemy).Name = _colorDefs.Enemy.Name;

            _service.CreateDeck(MB_ActorType.Player);
            _service.CreateDeck(MB_ActorType.Enemy);

            _pointerEventData = new PointerEventData(EventSystem.current);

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

            _playerTitle.Model = new MB_PlayerTitleModel() { Actor = MB_ActorType.Player };
            _enemyTitle.Model = new MB_PlayerTitleModel() { Actor = MB_ActorType.Enemy };
            _userCardsView.Model = new CardFanModel
            {
                RemainingCardAmount = 0,
                Actor = MB_ActorType.Player
            };
            _enemyCardsView.Model = new CardFanModel()
            {
                RemainingCardAmount = 0,
                Actor = MB_ActorType.Enemy
            };

            var player = _service.GetActor(MB_ActorType.Player);
            _userCardsView.AddStarterCards(player.Cards);

            var enemy = _service.GetActor(MB_ActorType.Enemy);
            _enemyCardsView.AddStarterCards(enemy.Cards);

            _userCardsView.UpdateCards();
            _enemyCardsView.UpdateCards();

            UpdatePlayers();

            _service.OnCardAdded += Service_OnCardAdded;
            _service.OnCardUsed += Service_OnCardUsed;
            _service.OnTimerTick += Service_OnTimerTick;
            _service.OnTurnStarted += Service_OnTurnStarted;

            _timerView.OnEndTurnClicked += TimerView_OnEndTurnClicked;
            UpdateTimer();

            FindFirstObjectByType<MB_GameplayLoop>().Begin(_service);
        }

        private void Update()
        {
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
                    if (temp.ModelRef.Actor == MB_ActorType.Enemy)
                    {
                        continue;
                    }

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

        private void UpdatePlayers()
        {
            UpdateActorTitle(_playerTitle.ModelRef);
            UpdateActorTitle(_enemyTitle.ModelRef);

            UpdateActorRemaningCards(MB_ActorType.Player);
            UpdateActorRemaningCards(MB_ActorType.Enemy);
        }

        private void UpdateActorTitle(MB_PlayerTitleModel model)
        {
            var actor = _service.GetActor(model.Actor);

            model.Name = actor.Name;
            model.Points = actor.Points;

            model.SetChanged();
        }

        private void UpdateActorRemaningCards(MB_ActorType actor)
        {
            var view = actor == MB_ActorType.Player ? _userCardsView : _enemyCardsView;

            var model = view.ModelRef;

            model.RemainingCardAmount = _service.GetActor(actor).Deck.Count;

            model.SetChanged();
        }

        private void UpdateTimer()
        {
            _timerView.Model = new MB_TimerModel
            {
                IsPlayedUsedCard = _isPlayerUsedCard,
                CurrentActor = _service.CurrentActor,
                SecondsLeft = (int)_service.TimeCountdown
            };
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
            var model = new MB_CardSelectionModel
            {
                IsVisible = _currentItem != null,
                Sprite = null,
                Name = null,
                Description = null,
                Points = 0,
                NameTextColor = _colorDefs.Player.Color,
            };

            if (model.IsVisible)
            {
                var staticCard = _currentItem.ModelRef.DynamicCard.StaticCard;
                var staticCard_v2 = staticCard.GetComponent<MB_StaticCard>();

                model.Sprite = staticCard_v2.GetPlayerSprite();
                model.Name = staticCard.Name;
                model.Description = staticCard_v2.Description;
                model.Points = staticCard_v2.Points;
            }

            _cardSelectionView.Model = model;
        }

        private void SetSelectedCard(MB_CardView card)
        {
            if (card != null)
            {
                card.ModelRef.IsSelected = true;
                card.OnPointerEnter();
            }

            if (card == null && _selectedCard != null)
            {
                _selectedCard.ModelRef.IsSelected = false;
            }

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

            model.IconColor =
                cell.Card != null
                    ? (
                        cell.Card.Actor == MB_ActorType.Player
                            ? _colorDefs.Player.Color
                            : _colorDefs.Enemy.Color
                    )
                    : Color.white;

            var staticCard_v2 =
                cell.Card != null ? cell.Card.StaticCard.GetComponent<MB_StaticCard>() : null;

            model.IconSprite = cell.Card != null ? staticCard_v2.CellSprite : null;
            model.IconShadowSprite = cell.Card != null ? staticCard_v2.IconShadowSprite : null;

            model.State = cell.CurrentState;
        }

        private void CellCollectionView_OnCellClicked(MB_CellItemView cell)
        {
            if (_selectedCard == null)
            {
                return;
            }

            var success = _service.UseCard(
                MB_ActorType.Player,
                _selectedCard.ModelRef.DynamicCard.Guid,
                cell.Index
            );

            if (!success)
            {
                Debug.Log("`_service.UseCard` returned false");
            }

            SetCurrentInteraction(null);
            SetSelectedCard(null);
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

        private void TimerView_OnEndTurnClicked()
        {
            _service.EndTurn(MB_ActorType.Player);
        }

        private void Service_OnCardAdded(MB_DynamicCard card)
        {
            var view =
                _service.CurrentActor == MB_ActorType.Player ? _userCardsView : _enemyCardsView;

            view.AddCard(card);
            view.UpdateCards();

            UpdatePlayers();
        }

        private void Service_OnCardUsed(MB_DynamicCard dynamicCard)
        {
            var view = dynamicCard.Actor == MB_ActorType.Player ? _userCardsView : _enemyCardsView;

            var cards = view.Cards;

            var cardView = cards.Find(x => x.ModelRef.DynamicCard.Guid == dynamicCard.Guid);

            cards.Remove(cardView);

            Destroy(cardView.gameObject);

            view.UpdateCards();
            view.UpdateCardIndices();

            if (dynamicCard.Actor == MB_ActorType.Player)
            {
                _isPlayerUsedCard = true;
            }

            UpdateTimer();

            UpdateCells();

            UpdateHistory();

            _audioManager.PlayOneShot(_soundCollection.PlayCard);

            UpdatePlayers();
        }

        private void Service_OnTimerTick()
        {
            UpdateTimer();
        }

        private void Service_OnTurnStarted()
        {
            _isPlayerUsedCard = false;
        }

        private void UpdateCellHoverState(bool isHovering)
        {
            if (_cellUnderMouseCursor == null)
            {
                return;
            }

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
                var item = items[i];
                var sprite = item.Card.StaticCard.GetComponent<MB_StaticCard>().CellSprite;
                var iconColor =
                    item.Card.Actor == MB_ActorType.Player
                        ? _colorDefs.Player.Color
                        : _colorDefs.Enemy.Color;

                _historyCollectionModel.ItemModels.Add(
                    new MB_HistoryItemModel { IconSprite = sprite, IconColor = iconColor }
                );
            }

            _historyCollectionModel.ItemModels.Reverse();

            _historyCollectionModel.SetChanged();
        }
    }
}
