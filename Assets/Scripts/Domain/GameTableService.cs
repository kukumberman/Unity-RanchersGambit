using System;
using System.Collections.Generic;
using System.Linq;
using Debug = UnityEngine.Debug;

public sealed class GameTableService
{
    public event Action OnSomethingChanged;
    public event Action OnShopCardPurchased;

    private List<DynamicCard> _luckyCards;
    private List<DynamicCard> _shopCards;
    private List<DynamicCard> _cardsForSell;
    private List<DynamicCard> _inventoryCards;
    private List<FarmCardSlot> _farmCards;

    private Random _rngLuckyCards;
    private Random _rngShopCards;

    private WeightedRandomWrapper<CardLuckyRandomWeightMono> _weightedRandomLuckyCards;
    private WeightedRandomWrapper<CardShopRandomWeightMono> _weightedRandomShopCards;

    private StaticCardsCollection _db;
    private GameTableConfig _config;

    private int _money;

    public int Money => _money;

    public IReadOnlyList<DynamicCard> LuckyCards => _luckyCards;
    public IReadOnlyList<DynamicCard> ShopCards => _shopCards;
    public IReadOnlyList<DynamicCard> InventoryCards => _inventoryCards;
    public IReadOnlyList<FarmCardSlot> FarmCards => _farmCards;

    public void StartWithSeed(int seed, StaticCardsCollection db, GameTableConfig config)
    {
        _db = db;
        _config = config;

        _rngLuckyCards = new Random(seed);
        _rngShopCards = new Random(seed + 1);

        _luckyCards = new();
        _shopCards = new();
        _cardsForSell = new();
        _inventoryCards = new();
        _farmCards = new();

        for (int i = 0; i < _config.HorizontalAmountOfCardsInFarm; i++)
        {
            var slot = new FarmCardSlot { Index = i, Cards = new() };
            _farmCards.Add(slot);
        }

        for (int i = 0; i < config.StarterInventoryCardIds.Count; i++)
        {
            var staticCard = _db.FindById(_config.StarterInventoryCardIds[i]);

            var card = new DynamicCard { Id = Guid.NewGuid(), StaticId = staticCard.Id };
            _inventoryCards.Add(card);
        }

        _money = _config.StartMoney;

        InitLuckyCards();
        InitShopCards();

        GenerateNewShopCards();
    }

    public PickLuckyCardResult PickNextLuckyCard()
    {
        var randomizedStaticCard = _weightedRandomLuckyCards.Next().GetComponent<StaticCardMono>();

        var newCard = new DynamicCard { Id = Guid.NewGuid(), StaticId = randomizedStaticCard.Id, };

        _luckyCards.Add(newCard);

        var containsDuplicates = CheckForLuckyDuplicates();

        if (containsDuplicates)
        {
            _luckyCards.Clear();
        }

        return new PickLuckyCardResult { Card = newCard, ContainsDuplicates = containsDuplicates, };
    }

    public void AcceptLuckyCards()
    {
        if (_luckyCards.Count == 0)
        {
            throw new Exception("this should never happen");
        }

        _inventoryCards.AddRange(_luckyCards);
        _luckyCards.Clear();

        SyncSomething();
    }

    public bool BuyShopCard(int index)
    {
        var card = _shopCards[index];

        if (card == null)
        {
            return false;
        }

        var staticCard = _db.FindById(card.StaticId);

        var priceComponent = staticCard.GetComponent<CardShopPurchasePriceMono>();
        var price = priceComponent.Amount;

        if (price > _money)
        {
            return false;
        }

        _money -= price;

        _shopCards[index] = null;

        _inventoryCards.Add(new DynamicCard { Id = Guid.NewGuid(), StaticId = staticCard.Id });

        OnShopCardPurchased.SafeInvoke();
        SyncSomething();

        return true;
    }

    public bool SellInventoryCard(Guid id)
    {
        var cardIndex = _inventoryCards.FindIndex(x => x.Id == id);

        if (cardIndex == -1)
        {
            return false;
        }

        var card = _inventoryCards[cardIndex];

        var staticCard = _db.FindById(card.StaticId);

        if (!staticCard.TryGetComponent<CardSellPriceMono>(out var _))
        {
            return false;
        }

        _cardsForSell.Add(card);

        _inventoryCards.RemoveAt(cardIndex);

        SyncSomething();

        return true;
    }

    public bool MoveCardToFarm(Guid guid, int slotIndex)
    {
        if (!(slotIndex >= 0 && slotIndex < _farmCards.Count))
        {
            throw new Exception("this should never happen");
        }

        var cardIndex = _inventoryCards.FindIndex(x => x.Id == guid);

        if (cardIndex == -1)
        {
            return false;
        }

        var card = _inventoryCards[cardIndex];
        var staticCard = _db.FindById(card.StaticId);

        var slot = _farmCards[slotIndex];

        if (
            staticCard.TryGetComponent<CardKindAnimalMono>(out var _)
            && FarmSlotContainsAnimal(slot)
        )
        {
            return false;
        }

        if (staticCard.TryGetComponent<CardKindFoodMono>(out var _) && FarmSlotContainsFood(slot))
        {
            return false;
        }

        slot.Cards.Add(card);

        _inventoryCards.RemoveAt(cardIndex);

        SyncSomething();

        return true;
    }

    private void TurnStarted()
    {
        // 1. Фаза прибутку. Нарахування золота за всі активні карти на фермі, а також за рослини, що були переміщені заздалегідь до ларьку.
        GenerateFarmProfit();
        SellCards();

        // 2. Фаза автоматичного врожаю. Поява нових карт ресурсів в інвентарі.
    }

    public void EndTurn()
    {
        // 5. Фаза голоду (раз на цикл). Перевірка лічильників ситості.
        // Обов’язкове споживання їжі тваринами. Видалення з’їдених карт і списання загиблих від голоду одиниць (та отримання бустерів за них).
        ApplyStarving();

        // 6. Фаза оновлення ринку (раз на фазу (хід).
        // Всі карти на ринку оновлюються змінюючись іншими відповідно до шансу випадіння на ринку (орієнтуючись на попит).
        GenerateNewShopCards();

        TurnStarted();

        SyncSomething();
    }

    private bool CheckForLuckyDuplicates()
    {
        if (_luckyCards.Count > 1)
        {
            var uniqueCards = new HashSet<string>(_luckyCards.Select(x => x.StaticId));

            if (_luckyCards.Count != uniqueCards.Count)
            {
                return true;
            }
        }

        return false;
    }

    private void ApplyStarving()
    {
        //
    }

    private void GenerateFarmProfit()
    {
        int amount = 0;

        foreach (var slot in _farmCards)
        {
            foreach (var card in slot.Cards)
            {
                var staticCard = _db.FindById(card.StaticId);

                if (staticCard.TryGetComponent<CardProducesMoneyEndTurnMono>(out var component))
                {
                    amount += component.Amount;
                }
            }
        }

        _money += amount;
    }

    private void SellCards()
    {
        var amount = CalculateSellProfit();

        _cardsForSell.Clear();

        _money += amount;
    }

    private void SyncSomething()
    {
        OnSomethingChanged.SafeInvoke();
    }

    private void InitLuckyCards()
    {
        var cards = _db.FindAll<CardLuckyRandomWeightMono>().ToArray();
        var components = cards.Select(x => x.GetComponent<CardLuckyRandomWeightMono>());

        _weightedRandomLuckyCards = new WeightedRandomWrapper<CardLuckyRandomWeightMono>(
            _rngLuckyCards
        );

        foreach (var item in components)
        {
            _weightedRandomLuckyCards.Add(item, item.Amount);
        }
    }

    private void InitShopCards()
    {
        var types = new Type[]
        {
            typeof(CardShopRandomWeightMono),
            typeof(CardShopPurchasePriceMono),
        };

        var cards = _db.FindAll(types, null).ToArray();
        var components = cards.Select(x => x.GetComponent<CardShopRandomWeightMono>());

        _weightedRandomShopCards = new WeightedRandomWrapper<CardShopRandomWeightMono>(
            _rngShopCards
        );

        foreach (var item in components)
        {
            _weightedRandomShopCards.Add(item, item.Amount);
        }
    }

    private void GenerateNewShopCards()
    {
        _shopCards.Clear();

        for (int i = 0; i < _config.AmountOfCardsInShopPerTurn; i++)
        {
            var randomizedStaticCard = _weightedRandomShopCards
                .Next()
                .GetComponent<StaticCardMono>();

            var newCard = new DynamicCard
            {
                Id = Guid.NewGuid(),
                StaticId = randomizedStaticCard.Id
            };

            _shopCards.Add(newCard);
        }
    }

    private bool FarmSlotContainsAnimal(FarmCardSlot slot)
    {
        var array = slot
            .Cards.Select(x => _db.FindById(x.StaticId))
            .Where(x => x.TryGetComponent<CardKindAnimalMono>(out var _))
            .ToArray();

        return array.Length > 0;
    }

    private bool FarmSlotContainsFood(FarmCardSlot slot)
    {
        var array = slot
            .Cards.Select(x => _db.FindById(x.StaticId))
            .Where(x => x.TryGetComponent<CardKindFoodMono>(out var _))
            .ToArray();

        return array.Length > 0;
    }

    public int CalculateSellProfit()
    {
        int amount = 0;

        foreach (var card in _cardsForSell)
        {
            var staticCard = _db.FindById(card.StaticId);

            if (staticCard.TryGetComponent<CardSellPriceMono>(out var sell))
            {
                amount += sell.Amount;
            }
            else
            {
                throw new Exception("this should never happen");
            }
        }

        return amount;
    }

    public sealed class PickLuckyCardResult
    {
        public DynamicCard Card;
        public bool ContainsDuplicates;
    }
}

public class DynamicCard
{
    public Guid Id;
    public string StaticId;
}

public sealed class FarmCardSlot
{
    public int Index;
    public List<DynamicCard> Cards;
}
