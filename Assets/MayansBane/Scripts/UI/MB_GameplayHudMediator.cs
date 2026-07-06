using System;
using Core;
using Game.Core.UI;
using Game.States;
using Game.UI.Hud;
using Injection;
using MayansBane.States;

namespace MayansBane.UI
{
    public sealed class GameplayHudModel : Observable
    {
        public sealed class Localization
        {
            //
        }

        public Localization I18N;
    }

    public interface IGameplayHudView : IHudWithModel<GameplayHudModel>
    {
        event Action OnMenuClicked;
    }

    public sealed class MB_GameplayHudMediator : Mediator<IGameplayHudView>
    {
        [Inject]
        private GameStateManager _gameStateManager;

        private GameplayHudModel _viewModel;

        protected override void Show()
        {
            _view.OnMenuClicked += View_OnMenuClicked;

            _viewModel = new GameplayHudModel
            {
                //
                I18N = new GameplayHudModel.Localization(),
            };

            _view.Model = _viewModel;
        }

        protected override void Hide()
        {
            _view.OnMenuClicked -= View_OnMenuClicked;
        }

        private void View_OnMenuClicked()
        {
            _gameStateManager.SwitchToState(new MB_MainMenuState());
        }
    }
}
