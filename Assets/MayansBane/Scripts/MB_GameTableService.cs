using System;
using System.Collections.Generic;
using Game.Utilities;

namespace MayansBane
{
    public sealed class MB_GameTableService
    {
        public event Action<MB_DynamicCard> OnCardAdded;
        public event Action<MB_DynamicCard> OnCardUsed;
        public event Action OnTurnStarted;
        public event Action OnTimerTick;

        private Cell[] _cells;
        private List<HistoryItem> _history;

        private readonly StaticCardsCollection _cardsCollection;
        private readonly Config _config;

        private MB_ActorType _currentActor;
        private Dictionary<MB_ActorType, MB_ActorData> _playersMap;

        private float _timeCountdown;

        public IReadOnlyList<Cell> Cells => _cells;
        public IReadOnlyList<HistoryItem> History => _history;
        public float TimeCountdown => _timeCountdown;
        public MB_ActorType CurrentActor => _currentActor;

        public MB_GameTableService(StaticCardsCollection cardsCollection, Config config)
        {
            _cardsCollection = cardsCollection;
            _config = config;

            _cells = new Cell[7 * 7];

            for (int i = 0; i < _cells.Length; i++)
            {
                _cells[i] = new Cell
                {
                    Index = i,
                    Card = null,
                    CurrentState = Cell.State.Default
                };
            }

            _cells[24].CurrentState = Cell.State.Locked;

            _history = new List<HistoryItem>();

            var player = new MB_ActorData(MB_ActorType.Player, _config.PlayerCardsSeed);
            var enemy = new MB_ActorData(MB_ActorType.Enemy, _config.BotCardsSeed);

            _playersMap = new Dictionary<MB_ActorType, MB_ActorData>
            {
                { player.Actor, player },
                { enemy.Actor, enemy },
            };

            _timeCountdown = _config.TurnDuration;
        }

        public void CreateDeck(MB_ActorType actorType)
        {
            var actor = _playersMap[actorType];

            for (int i = 0; i < _cardsCollection.AllCards.Count; i++)
            {
                var staticCard = _cardsCollection.AllCards[i];

                for (int j = 0; j < 2; j++)
                {
                    var card = new MB_DynamicCard
                    {
                        Guid = Guid.NewGuid(),
                        StaticCard = staticCard,
                        Actor = actorType
                    };

                    actor.Deck.Add(card);
                }
            }

            var seed =
                actorType == MB_ActorType.Player ? _config.PlayerCardsSeed : _config.BotCardsSeed;

            actor.Deck.Shuffle(new Random(seed));

            for (int i = 0; i < 5; i++)
            {
                DrawCard(actorType);
            }
        }

        public MB_DynamicCard DrawCard(MB_ActorType actorType)
        {
            var actor = _playersMap[actorType];

            var lastIndex = actor.Deck.Count - 1;
            var card = actor.Deck[lastIndex];
            actor.Deck.RemoveAt(lastIndex);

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

            if (!cell.IsEmpty())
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

        public void EndTurn(MB_ActorType actorType)
        {
            if (_currentActor != actorType)
            {
                throw new InvalidOperationException();
            }

            DrawCard(actorType);

            if (_currentActor == MB_ActorType.Enemy)
            {
                _currentActor = MB_ActorType.Player;
            }
            else
            {
                _currentActor = MB_ActorType.Enemy;
            }

            _timeCountdown = _config.TurnDuration;

            OnTimerTick.SafeInvoke();

            OnTurnStarted.SafeInvoke();
        }

        public MB_ActorData GetActor(MB_ActorType actorType)
        {
            return _playersMap[actorType];
        }

        public bool TickSecond()
        {
            return TickDelta(1f);
        }

        public bool TickDelta(float dt)
        {
            _timeCountdown -= dt;

            OnTimerTick.SafeInvoke();

            if (_timeCountdown <= 0)
            {
                EndTurn(_currentActor);

                return true;
            }

            return false;
        }

        [Serializable]
        public sealed class Config
        {
            public int TurnDuration;
            public int PlayerCardsSeed;
            public int BotCardsSeed;
        }

        public class Cell
        {
            public enum State
            {
                Default,
                Locked,
            }

            public int Index;
            public State CurrentState;
            public MB_DynamicCard Card;

            public bool IsEmpty()
            {
                return Card == null && CurrentState == State.Default;
            }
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
        public List<MB_DynamicCard> Deck;
        public string Name;
        public int Points;
        public Random Random;

        public MB_ActorData(MB_ActorType actor, int seed)
        {
            Actor = actor;
            Cards = new List<MB_DynamicCard>();
            Deck = new List<MB_DynamicCard>();
            Name = "";
            Points = 0;
            Random = new Random(seed);
        }
    }
}
