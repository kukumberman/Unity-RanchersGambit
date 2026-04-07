using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StaticCardsCollection : MonoBehaviour
{
    private List<StaticCardMono> _allCards;
    private Dictionary<string, StaticCardMono> _map;

    public IReadOnlyList<StaticCardMono> AllCards => _allCards;

    public void Setup()
    {
        _allCards = new List<StaticCardMono>(69);

        GetComponentsInChildren(false, _allCards);

        _map = _allCards.ToDictionary(x => x.Id, x => x);

        Debug.Log(_allCards.Count);
    }

    public StaticCardMono FindById(string id)
    {
        return _map[id];
    }

    public IEnumerable<StaticCardMono> FindAll<T>()
        where T : MonoBehaviour
    {
        foreach (var card in _allCards)
        {
            if (card.TryGetComponent<T>(out var _))
            {
                yield return card;
            }
        }
    }

    public IEnumerable<StaticCardMono> FindAll(Type[] include, Type[] exclude)
    {
        foreach (var card in _allCards)
        {
            bool valid = true;

            // must have all include components
            for (int i = 0; i < include.Length; i++)
            {
                if (!card.TryGetComponent(include[i], out _))
                {
                    valid = false;
                    break;
                }
            }

            if (!valid)
                continue;

            // must NOT have excluded components
            if (exclude != null)
            {
                for (int i = 0; i < exclude.Length; i++)
                {
                    if (card.TryGetComponent(exclude[i], out _))
                    {
                        valid = false;
                        break;
                    }
                }
            }

            if (valid)
                yield return card;
        }
    }
}
