using System;
using System.Collections.Generic;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using UnityEngine;

public sealed class GameTableHudModel : Observable
{
    public StaticCardsCollection CardsCollection;

    public GameTableState CurrentTableState;
    public int Money;
    public int SellProfit;
    public int RemainingDebt;
    public int CurrentFee;
    public int RemainingTurns;
    public bool LuckyCardsContainsDuplicates;
    public bool LuckyAttemptAvailable;
    public List<DynamicCard> LuckyCards;
    public IReadOnlyList<DynamicCard> ShopCards;
    public IReadOnlyList<DynamicCard> InventoryCards;
    public IReadOnlyList<FarmCardSlot> FarmCards;
    public IReadOnlyList<DynamicCard> ProducedCards;

    public Func<CardSellPriceMono, CardPriceInfo> FuncSellPriceConverter;
    public Func<CardShopPurchasePriceMono, CardPriceInfo> FuncPurchasePriceConverter;
}

public interface IGameTableHudView : IHudWithModel<GameTableHudModel>
{
    event Action<int> OnShopCardPurchaseButtonClicked;
    event Action OnPickNextLuckyCardButtonClicked;
    event Action OnAcceptLuckyCardsButtonClicked;
    event Action OnEndTurnButtonClicked;
    event Action OnInventoryButtonClicked;
}

public sealed class GameTableHudMediator : Mediator<IGameTableHudView>
{
    [Inject]
    private GameTableService _service;

    [Inject]
    private StaticCardsCollection _cardsCollection;

    [Inject]
    private HudManager _hudManager;

    private GameTableHudModel _viewModel;

    private MonoBehaviour _coroutineHost;
    private Coroutine _coroutine;

    private ProducableInventoryHudMediator _inventoryHud;

    protected override void Show()
    {
        _coroutineHost = _cardsCollection;

        _view.OnShopCardPurchaseButtonClicked += View_OnShopCardPurchaseButtonClicked;
        _view.OnPickNextLuckyCardButtonClicked += View_OnPickNextLuckyCardButtonClicked;
        _view.OnAcceptLuckyCardsButtonClicked += View_OnAcceptLuckyCardsButtonClicked;
        _view.OnEndTurnButtonClicked += View_OnEndTurnButtonClicked;
        _view.OnInventoryButtonClicked += View_OnInventoryButtonClicked;

        _service.OnSomethingChanged += Service_OnSomethingChanged;

        _viewModel = new GameTableHudModel
        {
            CardsCollection = _cardsCollection,
            LuckyCards = new List<DynamicCard>(_service.LuckyCards),
            ShopCards = _service.ShopCards,
            InventoryCards = _service.InventoryCards,
            FarmCards = _service.FarmCards,
            ProducedCards = _service.ProducedCards,
            FuncSellPriceConverter = _service.CalculateSellPriceInfo,
            FuncPurchasePriceConverter = _service.CalculatePurchasePriceInfo,
        };

        ViewModelInitNumbers();

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnShopCardPurchaseButtonClicked -= View_OnShopCardPurchaseButtonClicked;
        _view.OnPickNextLuckyCardButtonClicked -= View_OnPickNextLuckyCardButtonClicked;
        _view.OnAcceptLuckyCardsButtonClicked -= View_OnAcceptLuckyCardsButtonClicked;
        _view.OnEndTurnButtonClicked -= View_OnEndTurnButtonClicked;
        _view.OnInventoryButtonClicked -= View_OnInventoryButtonClicked;

        _service.OnSomethingChanged -= Service_OnSomethingChanged;

        if (_coroutine != null)
        {
            _coroutineHost.StopCoroutine(_coroutine);
        }
    }

    private void View_OnShopCardPurchaseButtonClicked(int index)
    {
        _service.BuyShopCard(index);
    }

    private void View_OnPickNextLuckyCardButtonClicked()
    {
        if (!_isLuckyBusy)
        {
            _coroutine = _cardsCollection.StartCoroutine(PickLuckyCardCoroutine());
        }
    }

    private void View_OnAcceptLuckyCardsButtonClicked()
    {
        if (!_isLuckyBusy)
        {
            _service.AcceptLuckyCards();

            _viewModel.LuckyCards.Clear();
            _viewModel.SetChanged();
        }
    }

    private void View_OnEndTurnButtonClicked()
    {
        _service.EndTurn();
    }

    private void View_OnInventoryButtonClicked()
    {
        _inventoryHud = _hudManager.ShowAdditional<ProducableInventoryHudMediator>();

        _inventoryHud.OnCloseClicked += InventoryHud_OnCloseClicked;
    }

    private void InventoryHud_OnCloseClicked()
    {
        _inventoryHud.OnCloseClicked -= InventoryHud_OnCloseClicked;
        _inventoryHud = null;

        _hudManager.HideAdditional<ProducableInventoryHudMediator>();
    }

    private void Service_OnSomethingChanged()
    {
        ViewModelInitNumbers();

        _viewModel.SetChanged();
    }

    private void ViewModelInitNumbers()
    {
        _viewModel.CurrentTableState = _service.CurrentState;
        _viewModel.Money = _service.Money;
        _viewModel.SellProfit = _service.CalculateSellProfit();
        _viewModel.RemainingDebt = _service.RemainingDebt;
        _viewModel.RemainingTurns = _service.RemainingTurns;
        _viewModel.CurrentFee = _service.CurrentFee;
        _viewModel.LuckyAttemptAvailable = _service.LuckyAttemptAvailable;
    }

    private bool _isLuckyBusy = false;

    private System.Collections.IEnumerator PickLuckyCardCoroutine()
    {
        _isLuckyBusy = true;

        var luckyCards = _viewModel.LuckyCards;
        luckyCards.Clear();
        luckyCards.AddRange(_service.LuckyCards);

        var result = _service.PickNextLuckyCard();

        luckyCards.Add(result.Card);

        _viewModel.LuckyCardsContainsDuplicates = result.ContainsDuplicates;
        _viewModel.LuckyCards = luckyCards;
        _viewModel.SetChanged();

        if (luckyCards.Count > 1)
        {
            yield return new WaitForSeconds(1f);
        }

        if (result.ContainsDuplicates)
        {
            luckyCards.Clear();
        }

        _viewModel.LuckyCardsContainsDuplicates = false;
        _viewModel.LuckyAttemptAvailable = _service.LuckyAttemptAvailable;
        _viewModel.SetChanged();

        _isLuckyBusy = false;
    }
}
