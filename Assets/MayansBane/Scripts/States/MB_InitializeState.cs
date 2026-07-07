using Game.Domain;
using Game.Enums;
using Game.Managers;
using Game.States;
using Injection;
using MayansBane.Enums;
using UnityEngine;

namespace MayansBane.States
{
    public sealed class MB_InitializeState : GameState
    {
        [Inject]
        private MB_StartBehaviour _game;

        [Inject]
        private Context _context;

        [Inject]
        private GameStateManager _gameStateManager;

        private MB_GameConfig _gameConfig;

        public override void Initialize()
        {
            _gameConfig = new();

            var gameModel = GameModel.Load<MB_GameModel>(_gameConfig);
            _context.Install(gameModel);
            _context.Install(_gameConfig);
            _context.Install(new MB_SettingsManager());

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

            _context.Install(hudManagerContainer);
            _context.Install(hudManagerContainer.Active);

            _context.ApplyInstall();

            _context.Get<MB_SettingsManager>().Apply();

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
                return new MB_MainMenuState();
            }

            switch (_game.InitialState)
            {
                case MB_StateType.MainMenu:
                    return new MB_MainMenuState();
                case MB_StateType.Gameplay:
                    return new MB_GameplayState();
                default:
                    Debug.LogWarning(
                        $"Initial switch for state [{_game.InitialState}] is not implemented"
                    );
                    return new MB_MainMenuState();
            }
        }
    }
}
