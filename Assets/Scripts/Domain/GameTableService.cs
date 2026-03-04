using System;
using System.Collections.Generic;
using System.Linq;
using Debug = UnityEngine.Debug;
using Mathf = UnityEngine.Mathf;

public sealed class GameTableService
{
    public event Action OnSomethingChanged;
    public event Action OnShopCardPurchased;

    private List<DynamicCard> _luckyCards;
    private List<DynamicCard> _shopCards;
    private List<DynamicCard> _cardsForSell;
    private List<DynamicCard> _inventoryCards;
    private List<FarmCardSlot> _farmCards;
    private List<DynamicCard> _producedCards;

    private Dictionary<MarketOverstockType, float> _mapOverstockTypeToPriceMultiplier;
    private Dictionary<string, int> _mapStaticIdToSellCountPerTurn;
    private Dictionary<string, int> _mapStaticIdToSellCountPerCycle;
    private Dictionary<string, MarketOverstockType> _mapStaticIdToOverstock;

    private Random _rngLuckyCards;
    private Random _rngShopCards;

    private WeightedRandomWrapper<CardLuckyRandomWeightMono> _weightedRandomLuckyCards;
    private WeightedRandomWrapper<CardShopRandomWeightMono> _weightedRandomShopCards;

    private StaticCardsCollection _db;
    private GameTableConfig _config;

    private int _money;
    private int _totalDebt;
    private int _remainingDebt;
    private int _currentFee;
    private int _remainingTurns;
    private int _remainingLuckyAttempts;

    private GameTableState _currentState;
    private int _cycleIndex;

    public int Money => _money;
    public int RemainingDebt => _remainingDebt;
    public int CurrentFee => _currentFee;
    public int RemainingTurns => _remainingTurns;
    public GameTableState CurrentState => _currentState;
    public bool LuckyAttemptAvailable => _remainingLuckyAttempts > 0;

    public IReadOnlyList<DynamicCard> LuckyCards => _luckyCards;
    public IReadOnlyList<DynamicCard> ShopCards => _shopCards;
    public IReadOnlyList<DynamicCard> InventoryCards => _inventoryCards;
    public IReadOnlyList<FarmCardSlot> FarmCards => _farmCards;
    public IReadOnlyList<DynamicCard> ProducedCards => _producedCards;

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
        _producedCards = new();

        _mapOverstockTypeToPriceMultiplier = new()
        {
            { MarketOverstockType.None, 1f },
            { MarketOverstockType.A, _config.MarketSurplus.MultiplierA },
            { MarketOverstockType.B, _config.MarketSurplus.MultiplierB },
        };
        _mapStaticIdToSellCountPerTurn = new();
        _mapStaticIdToSellCountPerCycle = new();
        _mapStaticIdToOverstock = new();

        new CardValidator(_db).Validate();

        for (int i = 0; i < _config.HorizontalAmountOfCardsInFarm; i++)
        {
            var slot = new FarmCardSlot { Index = i, Cards = new() };
            _farmCards.Add(slot);
        }

        for (int i = 0; i < _config.StarterInventoryCardIds.Count; i++)
        {
            var staticCard = _db.FindById(_config.StarterInventoryCardIds[i]);

            var card = new DynamicCard { Id = Guid.NewGuid(), StaticId = staticCard.Id };
            _inventoryCards.Add(card);
        }

        for (int i = 0; i < _config.StarterProducableCardIds.Count; i++)
        {
            var staticCard = _db.FindById(_config.StarterProducableCardIds[i]);

            var card = new DynamicCard { Id = Guid.NewGuid(), StaticId = staticCard.Id };
            _producedCards.Add(card);
        }

        _currentState = GameTableState.Playing;
        _cycleIndex = 0;

        _money = _config.StartMoney;
        _totalDebt = _config.Cycles.Aggregate(0, (acc, item) => acc + item.Fee);
        _remainingDebt = _totalDebt;
        _remainingTurns = _config.TurnsPerCycle;
        _currentFee = _config.Cycles[_cycleIndex].Fee;
        _remainingLuckyAttempts = _config.LuckyAttemptsPerTurn;

        InitLuckyCards();
        InitShopCards();

        GenerateNewShopCards();
    }

    public PickLuckyCardResult PickNextLuckyCard()
    {
        if (_remainingLuckyAttempts == 0)
        {
            throw new InvalidOperationException("this should never happen");
        }

        var randomizedStaticCard = _weightedRandomLuckyCards.Next().GetComponent<StaticCardMono>();

        var newCard = new DynamicCard { Id = Guid.NewGuid(), StaticId = randomizedStaticCard.Id, };

        _luckyCards.Add(newCard);

        var containsDuplicates = CheckForLuckyDuplicates();

        if (containsDuplicates)
        {
            _luckyCards.Clear();

            ConsumeLuckyAttempt();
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

        ConsumeLuckyAttempt();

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
        var price = CalculatePurchasePriceInfo(priceComponent).ResultingPrice;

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

    public bool SellProducableCard(Guid id)
    {
        var list = _producedCards;

        var cardIndex = list.FindIndex(x => x.Id == id);

        if (cardIndex == -1)
        {
            return false;
        }

        var card = list[cardIndex];

        var staticCard = _db.FindById(card.StaticId);

        if (!staticCard.TryGetComponent<CardSellPriceMono>(out var _))
        {
            return false;
        }

        _cardsForSell.Add(card);

        list.RemoveAt(cardIndex);

        SyncSomething();

        return true;
    }

    public bool MoveCardToFarm(Guid guid, int slotIndex)
    {
        if (MoveCardToFarm_Internal(guid, slotIndex, _inventoryCards))
        {
            return true;
        }

        var currentSlot = _farmCards.Find(slot => slot.Cards.FindIndex(x => x.Id == guid) != -1);

        if (currentSlot == null)
        {
            return false;
        }

        if (MoveCardToFarm_Internal(guid, slotIndex, currentSlot.Cards))
        {
            return true;
        }

        return false;
    }

    public bool MoveCardToFarm_Internal(Guid guid, int slotIndex, List<DynamicCard> list)
    {
        if (!(slotIndex >= 0 && slotIndex < _farmCards.Count))
        {
            throw new Exception("this should never happen");
        }

        var cardIndex = list.FindIndex(x => x.Id == guid);

        if (cardIndex == -1)
        {
            return false;
        }

        var card = list[cardIndex];
        var staticCard = _db.FindById(card.StaticId);

        var slot = _farmCards[slotIndex];

        if (slot.Cards.Count >= _config.VerticalAmountOfCardsInFarmSlot)
        {
            return false;
        }

        slot.Cards.Add(card);

        list.RemoveAt(cardIndex);

        SyncSomething();

        return true;
    }

    private void PerTurnUpdateMarketPrices()
    {
        foreach (var kvp in _mapStaticIdToSellCountPerTurn)
        {
            var amountThesholdReached = kvp.Value > _config.MarketSurplus.AmountBeforeOverstock;

            var currentOverstock = GetCurrentOverstockType(kvp.Key);

            if (amountThesholdReached)
            {
                if (currentOverstock == MarketOverstockType.None)
                {
                    _mapStaticIdToOverstock[kvp.Key] = MarketOverstockType.A;
                }
                else if (currentOverstock == MarketOverstockType.A)
                {
                    _mapStaticIdToOverstock[kvp.Key] = MarketOverstockType.B;
                }
            }
        }

        _mapStaticIdToSellCountPerTurn.Clear();
    }

    private void PerCycleUpdateMarketPrices()
    {
        var listOfIdsToReset = new List<string>();

        foreach (var kvp in _mapStaticIdToOverstock)
        {
            if (
                !_mapStaticIdToSellCountPerCycle.ContainsKey(kvp.Key)
                && kvp.Value != MarketOverstockType.None
            )
            {
                listOfIdsToReset.Add(kvp.Key);
            }
        }

        foreach (var id in listOfIdsToReset)
        {
            _mapStaticIdToOverstock[id] = MarketOverstockType.None;
        }

        _mapStaticIdToSellCountPerCycle.Clear();
    }

    private void TurnStarted()
    {
        // 1. Фаза прибутку. Нарахування золота за всі активні карти на фермі, а також за рослини, що були переміщені заздалегідь до ларьку.
        GenerateFarmProfit();
        SellCards();

        // 2. Фаза автоматичного врожаю. Поява нових карт ресурсів в інвентарі.
        GenerateProducableProfit();

        PerTurnUpdateMarketPrices();
    }

    public void EndTurn()
    {
        ThrowIfNotPlaying();

        _remainingTurns -= 1;

        // 5. Фаза голоду (раз на цикл). Перевірка лічильників ситості.
        // Обов’язкове споживання їжі тваринами. Видалення з’їдених карт і списання загиблих від голоду одиниць (та отримання бустерів за них).
        ApplyStarving();

        // 6. Фаза оновлення ринку (раз на фазу (хід).
        // Всі карти на ринку оновлюються змінюючись іншими відповідно до шансу випадіння на ринку (орієнтуючись на попит).
        GenerateNewShopCards();

        if (_remainingTurns == 0)
        {
            if (_currentFee > _money)
            {
                _currentState = GameTableState.Failed;
                SyncSomething();
                return;
            }

            _money -= _currentFee;
            _remainingDebt -= _currentFee;

            _cycleIndex += 1;

            if (_cycleIndex == _config.Cycles.Length)
            {
                _currentState = GameTableState.Success;
                SyncSomething();
                return;
            }

            _remainingTurns = _config.TurnsPerCycle;
            _currentFee = _config.Cycles[_cycleIndex].Fee;

            PerCycleUpdateMarketPrices();
        }

        _remainingLuckyAttempts = _config.LuckyAttemptsPerTurn;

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
        if (!(_remainingTurns == 0))
        {
            return;
        }

        foreach (var slot in _farmCards)
        {
            ApplyStarvingAtFarmSlot(slot);
        }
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

    private void GenerateProducableProfit()
    {
        foreach (var slot in _farmCards)
        {
            foreach (var card in slot.Cards)
            {
                var staticCard = _db.FindById(card.StaticId);

                if (staticCard.TryGetComponent<CardProducesCardEndTurnMono>(out var producable))
                {
                    foreach (var id in producable.Ids)
                    {
                        var newCard = _db.FindById(id);

                        _producedCards.Add(
                            new DynamicCard { Id = Guid.NewGuid(), StaticId = newCard.Id, }
                        );
                    }
                }
            }
        }
    }

    private void SellCards()
    {
        var amount = CalculateSellProfit();

        foreach (var card in _cardsForSell)
        {
            var staticCard = _db.FindById(card.StaticId);

            _mapStaticIdToSellCountPerTurn.TryGetValue(staticCard.Id, out var perTurnCount);
            _mapStaticIdToSellCountPerTurn[staticCard.Id] = perTurnCount + 1;

            _mapStaticIdToSellCountPerCycle.TryGetValue(staticCard.Id, out var perCycleCount);
            _mapStaticIdToSellCountPerCycle[staticCard.Id] = perCycleCount + 1;
        }

        _cardsForSell.Clear();

        _money += amount;
    }

    private bool IsAnimal(DynamicCard card, out CardKindAnimalMono animal)
    {
        return _db.FindById(card.StaticId).TryGetComponent(out animal);
    }

    private bool IsFood(DynamicCard card)
    {
        return _db.FindById(card.StaticId).TryGetComponent<CardKindFoodMono>(out var _);
    }

    private void ApplyStarvingAtFarmSlot(FarmCardSlot slot)
    {
        // Herbivore eats CardKindFoodMono (if present) or dies
        // Predator eats Herbivore (if present) or eats Predator (if present) or dies

        if (slot.Cards.Count == 0)
        {
            return;
        }

        var foods = slot.Cards.Where(x => IsFood(x)).Reverse().ToList();
        var animals = slot.Cards.Where(x => IsAnimal(x, out var _)).Reverse().ToList();

        var result = new List<DynamicCard>();

        var visited = new HashSet<Guid>();

        foreach (var card in (slot.Cards as IEnumerable<DynamicCard>).Reverse())
        {
            var survived = false;

            if (visited.Contains(card.Id))
            {
                continue;
            }

            visited.Add(card.Id);

            var staticCard = _db.FindById(card.StaticId);

            if (staticCard.TryGetComponent<CardKindAnimalMono>(out var animal))
            {
                if (animal.AnimalType == AnimalType.Herbivore)
                {
                    if (foods.Count > 0)
                    {
                        var food = foods[0];
                        foods.RemoveAt(0);
                        visited.Add(food.Id);
                        survived = true;
                    }
                }
                else if (animal.AnimalType == AnimalType.Predator)
                {
                    var herbivore = animals.FirstOrDefault(x =>
                        IsAnimal(x, out var temp) && temp.AnimalType == AnimalType.Herbivore
                    );

                    if (herbivore != null)
                    {
                        animals.Remove(herbivore);
                        visited.Add(herbivore.Id);
                        survived = true;
                    }
                    else
                    {
                        var otherPredator = animals.FirstOrDefault(x =>
                            IsAnimal(x, out var temp)
                            && x != card
                            && temp.AnimalType == AnimalType.Predator
                        );

                        if (otherPredator != null)
                        {
                            animals.Remove(otherPredator);
                            visited.Add(otherPredator.Id);
                            survived = true;
                        }
                    }
                }

                animals.Remove(card);
            }
            else if (staticCard.TryGetComponent<CardKindFoodMono>(out var _))
            {
                survived = true;

                foods.Remove(card);
            }
            else
            {
                throw new InvalidOperationException("this should never happen");
            }

            if (survived)
            {
                result.Add(card);
            }
        }

        slot.Cards.Clear();
        result.Reverse();
        slot.Cards.AddRange(result);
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

    private void ThrowIfNotPlaying()
    {
        if (_currentState != GameTableState.Playing)
        {
            throw new Exception("this should never happen");
        }
    }

    private void ConsumeLuckyAttempt()
    {
        _remainingLuckyAttempts -= 1;
    }

    private MarketOverstockType GetCurrentOverstockType(string staticCardId)
    {
        if (!_mapStaticIdToOverstock.ContainsKey(staticCardId))
        {
            _mapStaticIdToOverstock.Add(staticCardId, MarketOverstockType.None);
        }

        return _mapStaticIdToOverstock[staticCardId];
    }

    public CardPriceInfo CalculatePurchasePriceInfo(CardShopPurchasePriceMono component)
    {
        var staticCard = component.GetComponent<StaticCardMono>();

        var overstockType = MarketOverstockType.None;

        if (staticCard.TryGetComponent<CardProducesCardEndTurnMono>(out var producableComponent))
        {
            // todo Dima: there might be bug in the future if single card produces two different cards
            overstockType = GetCurrentOverstockType(producableComponent.Ids[0]);
        }

        var multiplier = _mapOverstockTypeToPriceMultiplier[overstockType];

        return new CardPriceInfo
        {
            OverstockType = overstockType,
            ResultingPrice = Mathf.CeilToInt(component.Amount * multiplier),
        };
    }

    public CardPriceInfo CalculateSellPriceInfo(CardSellPriceMono component)
    {
        var staticCard = component.GetComponent<StaticCardMono>();

        var overstockType = GetCurrentOverstockType(staticCard.Id);

        var multiplier = _mapOverstockTypeToPriceMultiplier[overstockType];

        return new CardPriceInfo
        {
            OverstockType = overstockType,
            ResultingPrice = Mathf.CeilToInt(component.Amount * multiplier),
        };
    }

    public int CalculateSellProfit()
    {
        int amount = 0;

        foreach (var card in _cardsForSell)
        {
            var staticCard = _db.FindById(card.StaticId);

            if (staticCard.TryGetComponent<CardSellPriceMono>(out var sell))
            {
                var priceInfo = CalculateSellPriceInfo(sell);
                amount += priceInfo.ResultingPrice;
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

    public DynamicCard GetCardOrNull(int index)
    {
        if (index >= 0 && index < Cards.Count)
        {
            return Cards[index];
        }

        return null;
    }
}

public enum GameTableState
{
    Playing,
    Failed,
    Success,
}

public enum MarketOverstockType
{
    None,
    A,
    B,
}

public struct CardPriceInfo
{
    public MarketOverstockType OverstockType;
    public int ResultingPrice;
}

public sealed class CardValidator
{
    private readonly StaticCardsCollection _db;

    public CardValidator(StaticCardsCollection db)
    {
        _db = db;
    }

    public void Validate()
    {
        ValidateProducables();
    }

    private void ValidateProducables()
    {
        var types = new Type[] { typeof(CardProducesCardEndTurnMono) };
        var cards = _db.FindAll(types, null);

        foreach (var card in cards)
        {
            var component = card.GetComponent<CardProducesCardEndTurnMono>();

            for (int i = 0; i < component.Ids.Count; i++)
            {
                string id = component.Ids[i];

                try
                {
                    var _ = _db.FindById(id);
                }
                catch (KeyNotFoundException)
                {
                    Debug.LogErrorFormat(
                        card.gameObject,
                        "<b>CardProducesCardEndTurnMono</b> Card with id `{0}` at index {1} not found",
                        id,
                        i
                    );
                }
            }
        }
    }
}
