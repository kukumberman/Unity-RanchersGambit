using System;
using System.Collections;
using System.Linq;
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
                    var cardIndex = random.Next(0, enemy.Cards.Count);
                    var card = enemy.Cards[cardIndex];

                    var emptyCells = _service.Cells.Where(x => x.IsEmpty()).ToArray();
                    var cellIndex = random.Next(0, emptyCells.Length);
                    var randomCell = emptyCells[cellIndex];

                    _service.UseCard(ENEMY, card.Guid, randomCell.Index);

                    yield return new WaitForSeconds(_enemyBot.WaitAfterCardUse);

                    _service.EndTurn(ENEMY);
                }
            }
        }

        [Serializable]
        private sealed class EnemyBotParams
        {
            public float WaitBeforeCardUse;
            public float WaitAfterCardUse;
        }
    }
}
