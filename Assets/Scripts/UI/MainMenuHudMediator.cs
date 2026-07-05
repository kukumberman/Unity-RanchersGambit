using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.States;
using Game.UI.Hud;
using Injection;
using Root.States;

namespace Root.UI
{
    public sealed class MainMenuHudModel : Observable
    {
        public sealed class Localization
        {
            //
        }

        public Localization I18N;
    }

    public interface IMainMenuHudView : IHudWithModel<MainMenuHudModel>
    {
        event Action OnPlayClicked;
        event Action OnExitClicked;
    }

    public sealed class MainMenuHudMediator : Mediator<IMainMenuHudView>
    {
        [Inject]
        private LocalizationManager _localizationManager;

        [Inject]
        private GameStateManager _gameStateManager;

        //[Inject]
        //private RanchersGambitGameConfig _gameConfig;

        [Inject]
        private RanchersGambitGameModel _gameModel;

        private MainMenuHudModel _viewModel;

        protected override void Show()
        {
            _localizationManager.OnLanguageChanged += LocalizationManager_OnLanguageChanged;

            _view.OnPlayClicked += View_OnPlayClicked;
            _view.OnExitClicked += View_OnExitClicked;

            _viewModel = new MainMenuHudModel
            {
                //
                I18N = new MainMenuHudModel.Localization(),
            };

            PopulateLocalizedText();

            _view.Model = _viewModel;
        }

        protected override void Hide()
        {
            _localizationManager.OnLanguageChanged -= LocalizationManager_OnLanguageChanged;

            _view.OnPlayClicked -= View_OnPlayClicked;
            _view.OnExitClicked -= View_OnExitClicked;
        }

        private void LocalizationManager_OnLanguageChanged()
        {
            PopulateLocalizedText();
        }

        private void View_OnPlayClicked()
        {
            _gameStateManager.SwitchToState(new RanchersGambitGameplayState());
        }

        private void View_OnExitClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            UnityEngine.Application.Quit();
#endif
        }

        private void PopulateLocalizedText()
        {
            _viewModel.SetChanged();
        }
    }
}
