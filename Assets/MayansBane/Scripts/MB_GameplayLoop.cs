using System;
using System.Collections;
using System.Linq;
using MayansBane.Cards.Components;
using UnityEngine;

namespace MayansBane
{
    public sealed class MB_GameplayLoop : MonoBehaviour
    {
        [SerializeField]
        private EnemyBotParams _enemyBot;

        private MB_GameTableService _service;

        public void Begin(MB_GameTableService service)
        {
            _service = service;

            StartCoroutine(TimerTick());
            StartCoroutine(EnemyBrain());
        }

        private IEnumerator TimerTick()
        {
            var wait = new WaitForSeconds(1);

            while (true)
            {
                yield return wait;
                _service.TickSecond();
            }
        }

        private IEnumerator EnemyBrain()
        {
            const MB_ActorType ENEMY = MB_ActorType.Enemy;

            var random = new System.Random(0);

            while (true)
            {
                yield return null;

                if (_service.CurrentActor == ENEMY)
                {
                    yield return new WaitForSeconds(_enemyBot.WaitBeforeCardUse);

                    var enemy = _service.GetActor(ENEMY);
                    var playableCards = enemy.Cards.Where(IsCardUsedByBot).ToArray();

                    if (playableCards.Length == 0)
                    {
                        Debug.LogError("playableCards.Length == 0");
                        yield break;
                    }

                    var cardIndex = random.Next(0, playableCards.Length);
                    var card = playableCards[cardIndex];

                    var emptyCells = _service.Cells.Where(x => x.IsEmpty()).ToArray();

                    if (emptyCells.Length == 0)
                    {
                        Debug.LogError("playableCards.Length == 0");
                        yield break;
                    }

                    var cellIndex = random.Next(0, emptyCells.Length);
                    var randomCell = emptyCells[cellIndex];

                    _service.UseCard(ENEMY, card.Guid, randomCell.Index);

                    yield return new WaitForSeconds(_enemyBot.WaitAfterCardUse);

                    _service.EndTurn(ENEMY);
                }
            }
        }

        private bool IsCardUsedByBot(MB_DynamicCard card)
        {
            var component = card.StaticCard.GetComponent<MB_CardUsedByBot>();

            return component != null;
        }

        [Serializable]
        private sealed class EnemyBotParams
        {
            public float WaitBeforeCardUse;
            public float WaitAfterCardUse;
        }
    }
}
