using System;
using System.Collections.Generic;
using System.Text;
using Game.UI.Hud;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class GameTableHudViewUGUI : BaseHudWithModel<GameTableHudModel>, IGameTableHudView
{
    public static readonly int kCardStackVerticalOffet = -35;

    public event Action<int> OnShopCardPurchaseButtonClicked;
    public event Action OnPickNextLuckyCardButtonClicked;
    public event Action OnAcceptLuckyCardsButtonClicked;
    public event Action OnEndTurnButtonClicked;
    public event Action OnInventoryButtonClicked;

    [SerializeField]
    private Text _txtMoney;

    [SerializeField]
    private Button _btnEndTurn;

    [SerializeField]
    private Text _txtSellProfit;

    [SerializeField]
    private Text _txtRemainingDebt;

    [SerializeField]
    private Text _txtCurrentFeeAndTurns;

    [Header("Table state")]
    [SerializeField]
    private GameObject _stateWhenEnded;

    [SerializeField]
    private GameObject _stateFailed;

    [SerializeField]
    private GameObject _stateSuccess;

    [Header("Lucky")]
    [SerializeField]
    private Button _btnPickNextLuckyCard;

    [Header("Prefab")]
    [SerializeField]
    private CardViewUGUI _cardPrefab;

    [Header("Shop")]
    [SerializeField]
    private ShopCardViewUGUI _shopCardPrefab;

    [SerializeField]
    private Transform _shopCardCollectionParent;

    [Header("Inventory")]
    [SerializeField]
    private Transform _inventoryCardCollectionParent;

    [SerializeField]
    private Button _btnInventory;

    [Header("Farm")]
    [SerializeField]
    private Transform _farmCardCollectionParent;

    [SerializeField]
    private FarmCardSlotViewUGUI _farmCardSlotPrefab;

    [Space]
    [SerializeField]
    private ProducableCardsCollectionViewUGUI _producableCardsCollection;

    [SerializeField]
    private LuckyCardsCollectionViewUGUI _luckyCardsCollection;

    protected override void OnEnable()
    {
        _btnEndTurn.onClick.AddListener(ButtonEndTurnClickHandler);
        _btnPickNextLuckyCard.onClick.AddListener(ButtonPickNextLuckyCardClickHandler);
        _btnInventory.onClick.AddListener(ButtonInventoryClickHandler);

        _luckyCardsCollection.OnSaveButtonClicked += LuckyCardsCollection_OnSaveButtonClicked;
        _luckyCardsCollection.OnSeekButtonClicked += LuckyCardsCollection_OnSeekButtonClicked;
    }

    protected override void OnDisable()
    {
        _btnEndTurn.onClick.RemoveListener(ButtonEndTurnClickHandler);
        _btnPickNextLuckyCard.onClick.RemoveListener(ButtonPickNextLuckyCardClickHandler);
        _btnInventory.onClick.RemoveListener(ButtonInventoryClickHandler);

        _luckyCardsCollection.OnSaveButtonClicked -= LuckyCardsCollection_OnSaveButtonClicked;
        _luckyCardsCollection.OnSeekButtonClicked -= LuckyCardsCollection_OnSeekButtonClicked;
    }

    protected override void OnModelChanged(GameTableHudModel model)
    {
        _btnPickNextLuckyCard.gameObject.SetActive(model.LuckyAttemptAvailable);

        _txtMoney.text = string.Format("Money: {0}", model.Money);
        _txtSellProfit.text = string.Format("Sell profit: {0}", model.SellProfit);
        _txtRemainingDebt.text = string.Format("Remaining debt: {0}", model.RemainingDebt);
        _txtCurrentFeeAndTurns.text = string.Format(
            "Fee: {0} (in {1} turns)",
            model.CurrentFee,
            model.RemainingTurns
        );

        _stateWhenEnded.SetActive(model.CurrentTableState != GameTableState.Playing);
        _stateFailed.SetActive(model.CurrentTableState == GameTableState.Failed);
        _stateSuccess.SetActive(model.CurrentTableState == GameTableState.Success);

        SyncLuckyCards();
        SyncShopCards();
        SyncInventoryCards();
        SyncFarmCards();
        SyncProducableCards();
    }

    private void ButtonEndTurnClickHandler()
    {
        OnEndTurnButtonClicked.SafeInvoke();
    }

    private void ButtonPickNextLuckyCardClickHandler()
    {
        OnPickNextLuckyCardButtonClicked.SafeInvoke();
    }

    private void ButtonInventoryClickHandler()
    {
        OnInventoryButtonClicked.SafeInvoke();
    }

    private void LuckyCardsCollection_OnSaveButtonClicked()
    {
        OnAcceptLuckyCardsButtonClicked.SafeInvoke();
    }

    private void LuckyCardsCollection_OnSeekButtonClicked()
    {
        OnPickNextLuckyCardButtonClicked.SafeInvoke();
    }

    private void SyncLuckyCards()
    {
        var collectionModel = new LuckyCardsCollectionModel
        {
            CardModels = new List<CardViewModel>(),
        };

        collectionModel.LuckyCardsContainsDuplicates = Model.LuckyCardsContainsDuplicates;

        for (int i = 0; i < Model.LuckyCards.Count; i++)
        {
            var staticCard = Model.CardsCollection.FindById(Model.LuckyCards[i].StaticId);

            var cardModel = new CardViewModel();
            UpdateCardViewModel(cardModel, staticCard);
            cardModel.Guid = Model.LuckyCards[i].Id;

            collectionModel.CardModels.Add(cardModel);
        }

        _luckyCardsCollection.Model = collectionModel;

        _luckyCardsCollection.gameObject.SetActive(Model.LuckyCards.Count > 0);

        if (_luckyCardsCollection.gameObject.activeSelf)
        {
            LuckyCollectionLookAtCamera();
        }
    }

    private void SyncShopCards()
    {
        _shopCardCollectionParent.DestroyChildrens();

        for (int i = 0; i < Model.ShopCards.Count; i++)
        {
            var item = Instantiate(_shopCardPrefab, _shopCardCollectionParent);

            item.OnPurchaseButtonClicked += Item_OnPurchaseButtonClicked;

            if (Model.ShopCards[i] == null)
            {
                item.Model = new ShopCardViewModel
                {
                    Index = i,
                    CardModel = null,
                    PriceInfo = new CardPriceInfo
                    {
                        OverstockType = MarketOverstockType.None,
                        ResultingPrice = 0
                    },
                    EnoughMoney = false,
                };

                continue;
            }

            var staticCard = Model.CardsCollection.FindById(Model.ShopCards[i].StaticId);

            var priceComponent = staticCard.GetComponent<CardShopPurchasePriceMono>();
            var priceInfo = Model.FuncPurchasePriceConverter(priceComponent);

            var cardModel = new CardViewModel();
            UpdateCardViewModel(cardModel, staticCard);
            cardModel.Guid = Model.ShopCards[i].Id;

            item.Model = new ShopCardViewModel
            {
                Index = i,
                PriceInfo = priceInfo,
                CardModel = cardModel,
                EnoughMoney = Model.Money >= priceInfo.ResultingPrice,
            };
        }
    }

    private void SyncInventoryCards()
    {
        _inventoryCardCollectionParent.DestroyChildrens();

        for (int i = 0; i < Model.InventoryCards.Count; i++)
        {
            var item = Instantiate(_cardPrefab, _inventoryCardCollectionParent);

            var draggable = item.gameObject.AddComponent<DraggableCard>();
            draggable.Setup();
            draggable.Collection = DraggableCard.CollectionType.Inventory;

            var staticCard = Model.CardsCollection.FindById(Model.InventoryCards[i].StaticId);

            var cardModel = new CardViewModel();
            UpdateCardViewModel(cardModel, staticCard);
            cardModel.Guid = Model.InventoryCards[i].Id;

            item.Model = cardModel;
        }
    }

    private void SyncFarmCards()
    {
        _farmCardCollectionParent.DestroyChildrens();

        for (int i = 0; i < Model.FarmCards.Count; i++)
        {
            var slot = Model.FarmCards[i];
            var item = Instantiate(_farmCardSlotPrefab, _farmCardCollectionParent);

            var modelList = new List<CardViewModel>();

            foreach (var card in slot.Cards)
            {
                var staticCard = Model.CardsCollection.FindById(card.StaticId);

                var cardModel = new CardViewModel();
                UpdateCardViewModel(cardModel, staticCard);
                cardModel.Guid = card.Id;

                modelList.Add(cardModel);
            }

            item.Model = new FarmCardSlotModel
            {
                CardPrefab = _cardPrefab,
                Index = i,
                CardModels = modelList,
            };
        }
    }

    private void SyncProducableCards()
    {
        var collectionModel = new ProducableCardsCollectionModel
        {
            CardModels = new List<CardViewModel>()
        };

        for (int i = 0; i < Model.ProducedCards.Count; i++)
        {
            var staticCard = Model.CardsCollection.FindById(Model.ProducedCards[i].StaticId);

            var cardModel = new CardViewModel();
            UpdateCardViewModel(cardModel, staticCard);
            cardModel.Guid = Model.ProducedCards[i].Id;

            collectionModel.CardModels.Add(cardModel);
        }

        _producableCardsCollection.Model = collectionModel;
    }

    private void Item_OnPurchaseButtonClicked(int index)
    {
        OnShopCardPurchaseButtonClicked.SafeInvoke(index);
    }

    private void LuckyCollectionLookAtCamera()
    {
        // todo: probably expand semi transparent black background to cover full area of wide screen
        // or avoid all related problems just by moving entire widget to its own hud under "screen space overlay" canvas

        var canvas = gameObject.GetComponentInParent<Canvas>();

        if (canvas.renderMode != RenderMode.WorldSpace)
        {
            return;
        }

        var camera = canvas.worldCamera;

        var canvasPixelSize = canvas.renderingDisplaySize;
        var canvasWorldSize = canvasPixelSize * canvas.transform.localScale;

        float fov = camera.fieldOfView * Mathf.Deg2Rad;
        float distance = canvasWorldSize.y / (2f * Mathf.Tan(fov / 2f));

        var camTransform = camera.transform;
        var container = _luckyCardsCollection.transform;

        container.position = camTransform.position + camTransform.forward * distance;
        container.up = camTransform.up;
        container.forward = camTransform.forward;
    }

    public void UpdateCardViewModel(CardViewModel model, StaticCardMono staticCard)
    {
        model.Name = staticCard.Name;
        model.Sprite = staticCard.Sprite;
        model.Description = GetCardDescription(staticCard);
    }

    private static readonly StringBuilder s_Sb = new StringBuilder(256);

    private string GetCardDescription(StaticCardMono staticCard)
    {
        if (staticCard.TryGetComponent<CardKindAnimalMono>(out var animal))
        {
            s_Sb.AppendLine(animal.AnimalType.ToString());
        }

        if (staticCard.TryGetComponent<CardKindFoodMono>(out var _))
        {
            s_Sb.AppendLine("Food");
        }

        if (staticCard.TryGetComponent<CardSellPriceMono>(out var sell))
        {
            var priceInfo = Model.FuncSellPriceConverter(sell);
            s_Sb.AppendLine(
                priceInfo.OverstockType == MarketOverstockType.None
                    ? string.Format("Sells for {0}", priceInfo.ResultingPrice)
                    : string.Format(
                        "Sells for {0} ({1})",
                        priceInfo.ResultingPrice,
                        priceInfo.OverstockType
                    )
            );
        }

        if (staticCard.TryGetComponent<CardProducesMoneyEndTurnMono>(out var endTurn))
        {
            s_Sb.AppendLine(string.Format("Produces {0}", endTurn.Amount));
        }

        var text = s_Sb.ToString();

        s_Sb.Clear();

        return text;
    }
}
