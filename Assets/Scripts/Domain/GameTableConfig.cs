using System;
using System.Collections.Generic;

[Serializable]
public sealed class GameTableConfig
{
    public int StartMoney;
    public int AmountOfCardsInShopPerTurn;
    public int HorizontalAmountOfCardsInFarm;
    public int LuckyAttemptsPerTurn;
    public List<string> StarterInventoryCardIds;
    public int TurnsPerCycle;
    public GameCycle[] Cycles;
}

[Serializable]
public sealed class GameCycle
{
    public int Fee;
}
