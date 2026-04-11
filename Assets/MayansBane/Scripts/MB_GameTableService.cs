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
        private List<MB_DynamicCard> _cards;

        private readonly StaticCardsCollection _cardsCollection;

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

            _cards = new List<MB_DynamicCard>();
        }

        public MB_DynamicCard AddCard()
        {
            var randomIndex = _cards.Count % _cardsCollection.AllCards.Count;
            var staticCard = _cardsCollection.AllCards[randomIndex];

            var card = new MB_DynamicCard { Guid = Guid.NewGuid(), StaticCard = staticCard, };

            _cards.Add(card);

            OnCardAdded.SafeInvoke(card);

            return card;
        }

        public bool UseCard(Guid id, int cellIndex)
        {
            if (!(cellIndex >= 0 && cellIndex < _cells.Length))
            {
                throw new InvalidOperationException();
            }

            var cell = _cells[cellIndex];

            if (cell.Card != null)
            {
                return false;
            }

            var card = _cards.Find(x => x.Guid == id);

            if (card == null)
            {
                return false;
            }

            _cards.Remove(card);

            cell.Card = card;

            _history.Add(new HistoryItem { CellIndex = cellIndex, Card = card, });

            OnCardUsed.SafeInvoke(card);

            return true;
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
    }
}
