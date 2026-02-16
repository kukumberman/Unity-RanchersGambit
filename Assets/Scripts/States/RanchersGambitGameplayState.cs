using System;
using Game.Managers;
using Game.States;
using Injection;
using Root.UI;

namespace Root.States
{
    public sealed class RanchersGambitGameplayState : GameState
    {
        [Inject]
        private Context _context;

        [Inject]
        private HudManager _hudManager;

        [Inject]
        private StaticCardsCollection _cardsCollection;

        [Inject]
        private RanchersGambitStartBehaviour _game;

        private GameTableService _service;

        public override void Initialize()
        {
            _cardsCollection.Setup();

            _service = new GameTableService();

            _context.Install(_service);

            var seed = _game.OverrideInitialSeed ? _game.InitialSeed : (int)DateTime.Now.Ticks;

            _service.StartWithSeed(seed, _cardsCollection, _game.GameTableConfig);

            _hudManager.ShowAdditional<GameTableHudMediator>();

            _hudManager.ShowAdditional<GameplayHudMediator>();
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<GameplayHudMediator>();

            _hudManager.HideAdditional<GameTableHudMediator>();
        }
    }
}
