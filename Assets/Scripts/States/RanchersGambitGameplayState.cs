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

        [Inject("HudManager_UGUI_WorldSpace")]
        private HudManager _hudManagerWorldSpace;

        [Inject]
        private StaticCardsCollection _cardsCollection;

        [Inject]
        private RanchersGambitStartBehaviour _game;

        private GameTableService _service;

        private HudManager _preferredHudManager;

        public override void Initialize()
        {
            _preferredHudManager = _game.UseWorldSpaceCanvas ? _hudManagerWorldSpace : _hudManager;

            _cardsCollection.Setup();

            _service = new GameTableService();

            _context.Install(_service);

            var seed = _game.OverrideInitialSeed ? _game.InitialSeed : (int)DateTime.Now.Ticks;

            _service.StartWithSeed(seed, _cardsCollection, _game.GameTableConfig);

            _preferredHudManager.ShowAdditional<GameTableHudMediator>();

            _hudManager.ShowAdditional<GameplayHudMediator>();
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<GameplayHudMediator>();

            _preferredHudManager.HideAdditional<GameTableHudMediator>();
        }
    }
}
