using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using UnityEngine;

public sealed class ProducableInventoryHudModel : Observable
{
    public ProducableCardSlotModel[] SlotModels;
    public int SellProfit;
}

public interface IProducableInventoryHudView : IHudWithModel<ProducableInventoryHudModel>
{
    event Action OnCloseButtonClicked;
    event Action<ProducableCardSlotViewUGUI> OnSellButtonClicked;
    event Action<ProducableCardSlotViewUGUI> OnAddButtonClicked;
    event Action<ProducableCardSlotViewUGUI> OnRemoveButtonClicked;
}

public sealed class ProducableInventoryHudMediator : Mediator<IProducableInventoryHudView>
{
    public event Action OnCloseClicked;

    [Inject]
    private GameTableService _service;

    [Inject]
    private StaticCardsCollection _cardsCollection;

    private ProducableInventoryHudModel _viewModel;

    protected override void Show()
    {
        _view.OnCloseButtonClicked += View_OnCloseButtonClicked;

        _service.OnSomethingChanged += Service_OnSomethingChanged;

        _viewModel = new ProducableInventoryHudModel
        {
            SellProfit = _service.CalculateSellProfit(),
        };

        UpdateSlotModels();

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;

        _service.OnSomethingChanged -= Service_OnSomethingChanged;
    }

    private void View_OnCloseButtonClicked()
    {
        OnCloseClicked.SafeInvoke();
    }

    private void Service_OnSomethingChanged()
    {
        _viewModel.SellProfit = _service.CalculateSellProfit();

        _viewModel.SetChanged();
    }

    private void UpdateSlotModels()
    {
        var dict = new Dictionary<string, int>();

        for (int i = 0; i < _service.ProducedCards.Count; i++)
        {
            var card = _service.ProducedCards[i];

            if (!dict.ContainsKey(card.StaticId))
            {
                dict.Add(card.StaticId, 1);
            }
            else
            {
                var amount = dict[card.StaticId];
                dict[card.StaticId] = amount + 1;
            }
        }

        // todo: use better way and not this
        var gameTableHud = GameObject.FindAnyObjectByType<GameTableHudViewUGUI>();

        var models = dict.Select(
                (kvp, index) =>
                {
                    var model = new ProducableCardSlotModel();

                    var staticCard = _cardsCollection.FindById(kvp.Key);

                    var cardModel = new CardViewModel();
                    gameTableHud.UpdateCardViewModel(cardModel, staticCard);

                    model.Index = index;
                    model.CardModel = cardModel;
                    model.CurrentAmount = 0;
                    model.MaxAmount = kvp.Value;
                    model.Profit = 0;

                    return model;
                }
            )
            .ToArray();

        _viewModel.SlotModels = models;
    }
}
