using System;
using System.Collections.Generic;

[Serializable]
public sealed class GameTableConfig
{
    public int StartMoney;
    public int AmountOfCardsInShopPerTurn;
    public int HorizontalAmountOfCardsInFarm;
    public int VerticalAmountOfCardsInFarmSlot;
    public int LuckyAttemptsPerTurn;
    public MarketSurplus MarketSurplus;
    public List<string> StarterInventoryCardIds;
    public List<string> StarterProducableCardIds;
    public int TurnsPerCycle;
    public GameCycle[] Cycles;
}

[Serializable]
public sealed class GameCycle
{
    public int Fee;
}

[Serializable]
public sealed class MarketSurplus
{
    public int AmountBeforeOverstock;
    public float MultiplierA = 0.7f;
    public float MultiplierB = 0.1f;
}
