using System;
using System.Collections.Generic;

namespace MayansBane
{
    public sealed class MB_GameTableService
    {
        public event Action<MB_DynamicCard> OnCardAdded;
        public event Action<MB_DynamicCard> OnCardUsed;

        private Cell[] _cells;
        private List<HistoryItem> _history;

        private readonly StaticCardsCollection _cardsCollection;

        public MB_ActorType _currentActor;
        public Dictionary<MB_ActorType, MB_ActorData> _playersMap;

        public IReadOnlyList<Cell> Cells => _cells;
        public IReadOnlyList<HistoryItem> History => _history;

        public MB_GameTableService(StaticCardsCollection cardsCollection)
        {
            _cardsCollection = cardsCollection;

            _cells = new Cell[7 * 7];

            for (int i = 0; i < _cells.Length; i++)
            {
                _cells[i] = new Cell { Card = null };
            }

            _history = new List<HistoryItem>();

            var player = new MB_ActorData(MB_ActorType.Player);
            var enemy = new MB_ActorData(MB_ActorType.Enemy);

            _playersMap = new Dictionary<MB_ActorType, MB_ActorData>
            {
                { player.Actor, player },
                { enemy.Actor, enemy },
            };
        }

        public MB_DynamicCard AddCard(MB_ActorType actorType)
        {
            if (_currentActor != actorType)
            {
                throw new InvalidOperationException();
            }

            var actor = _playersMap[actorType];

            var randomIndex = actor.Cards.Count % _cardsCollection.AllCards.Count;
            var staticCard = _cardsCollection.AllCards[randomIndex];

            var card = new MB_DynamicCard { Guid = Guid.NewGuid(), StaticCard = staticCard, };

            actor.Cards.Add(card);

            OnCardAdded.SafeInvoke(card);

            return card;
        }

        public bool UseCard(MB_ActorType actorType, Guid id, int cellIndex)
        {
            if (_currentActor != actorType)
            {
                throw new InvalidOperationException();
            }

            var actor = _playersMap[actorType];

            if (!(cellIndex >= 0 && cellIndex < _cells.Length))
            {
                throw new InvalidOperationException();
            }

            var cell = _cells[cellIndex];

            if (cell.Card != null)
            {
                return false;
            }

            var card = actor.Cards.Find(x => x.Guid == id);

            if (card == null)
            {
                return false;
            }

            var staticCard_v2 = card.StaticCard.GetComponent<MB_StaticCard>();
            actor.Points += staticCard_v2.Points;

            actor.Cards.Remove(card);

            cell.Card = card;

            _history.Add(new HistoryItem { CellIndex = cellIndex, Card = card, });

            OnCardUsed.SafeInvoke(card);

            return true;
        }

        public MB_ActorData GetActor(MB_ActorType actorType)
        {
            return _playersMap[actorType];
        }

        public bool IsCellEmpty(int index)
        {
            return _cells[index].Card == null;
        }

        public class Cell
        {
            public MB_DynamicCard Card;
        }

        public class HistoryItem
        {
            public int CellIndex;
            public MB_DynamicCard Card;
        }
    }

    public sealed class MB_DynamicCard
    {
        public Guid Guid;
        public StaticCardMono StaticCard;
        public MB_ActorType Actor;
    }

    public enum MB_ActorType
    {
        Player,
        Enemy,
    }

    public class MB_ActorData
    {
        public MB_ActorType Actor;
        public List<MB_DynamicCard> Cards;
        public string Name;
        public int Points;

        public MB_ActorData(MB_ActorType actor)
        {
            Actor = actor;
            Cards = new List<MB_DynamicCard>();
            Name = "";
            Points = 0;
        }
    }
}
