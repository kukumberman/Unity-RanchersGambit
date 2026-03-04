using Game.Core.UI;
using Game.Domain;
using Game.Enums;
using Game.Managers;
using Game.States;
using Injection;
using Root.Enums;
using UnityEngine;

namespace Root.States
{
    public sealed class RanchersGambitInitializeState : GameState
    {
        [Inject]
        private GameView2 _gameView2;

        [Inject]
        private RanchersGambitStartBehaviour _game;

        [Inject]
        private Context _context;

        [Inject]
        private GameStateManager _gameStateManager;

        private RanchersGambitGameConfig _gameConfig;

        public override void Initialize()
        {
            _gameConfig = new();

            var gameModel = GameModel.Load<RanchersGambitGameModel>(_gameConfig);
            _context.Install(gameModel);
            _context.Install(_gameConfig);

            // todo
            _context.Install(new LocalizationManager(null).CreateFromJson("{}"));

            var hudManagerContainer = new HudManagerContainer()
            {
                UGUI = _context.GetByName("HudManager_UGUI") as HudManager,
                UITK = _context.GetByName("HudManager_UITK") as HudManager,
                Active = null,
            };

            hudManagerContainer.Active = hudManagerContainer.UGUI;
            hudManagerContainer.Active.Orientation = HudOrientation.Default;

            _context.InstallByName(
                "HudManager_UGUI_WorldSpace",
                new HudManager(new HudFactoryUGUI(_gameView2.CanvasWorldSpace))
            );
            _context.Install(hudManagerContainer);
            _context.Install(hudManagerContainer.Active);

            _context.ApplyInstall();

            var nextState = GetNextState();
            _gameStateManager.SwitchToState(nextState);
        }

        public override void Dispose()
        {
            //
        }

        private GameState GetNextState()
        {
            if (!_game.OverrideInitialState)
            {
                return new RanchersGambitMainMenuState();
            }

            switch (_game.InitialState)
            {
                case StateType.MainMenu:
                    return new RanchersGambitMainMenuState();
                case StateType.Gameplay:
                    return new RanchersGambitGameplayState();
                default:
                    Debug.LogWarning(
                        $"Initial switch for state [{_game.InitialState}] is not implemented"
                    );
                    return new RanchersGambitMainMenuState();
            }
        }
    }
}
