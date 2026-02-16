using System;
using System.Collections.Generic;

public sealed class WeightedRandom<T>
{
    public sealed class Item
    {
        public T Data;
        public int Weight;
    }

    private List<Item> _items;
    private int _totalWeight;

    public WeightedRandom()
    {
        _items = new(64);
    }

    public void Add(T data, int weight)
    {
        _items.Add(new Item { Data = data, Weight = weight });
        _totalWeight += weight;
    }

    public void Clear()
    {
        _items.Clear();
        _totalWeight = 0;
    }

    public T Next(Random random)
    {
        int r = random.Next(_totalWeight);

        foreach (var item in _items)
        {
            if (r < item.Weight)
                return item.Data;

            r -= item.Weight;
        }

        throw new InvalidOperationException();
    }
}

public sealed class WeightedRandomWrapper<T>
{
    private Random _random;
    private WeightedRandom<T> _weightedRandom;

    public WeightedRandomWrapper(Random random)
    {
        _random = random;
        _weightedRandom = new();
    }

    public void Add(T data, int weight)
    {
        _weightedRandom.Add(data, weight);
    }

    public void Clear()
    {
        _weightedRandom.Clear();
    }

    public T Next()
    {
        return _weightedRandom.Next(_random);
    }
}
