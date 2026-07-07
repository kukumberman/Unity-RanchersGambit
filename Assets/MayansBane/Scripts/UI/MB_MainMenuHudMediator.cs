using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.States;
using Game.UI.Hud;
using Injection;
using MayansBane.States;

namespace MayansBane.UI
{
    public sealed class MainMenuHudModel : Observable
    {
        public SettingsHudModel SettingsModel;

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
        event Action OnSettingsChanged;
    }

    public sealed class MB_MainMenuHudMediator : Mediator<IMainMenuHudView>
    {
        [Inject]
        private LocalizationManager _localizationManager;

        [Inject]
        private GameStateManager _gameStateManager;

        //[Inject]
        //private MB_GameConfig _gameConfig;

        [Inject]
        private MB_GameModel _gameModel;

        [Inject]
        private MB_SettingsManager _settingsManager;

        private MainMenuHudModel _viewModel;

        protected override void Show()
        {
            _localizationManager.OnLanguageChanged += LocalizationManager_OnLanguageChanged;

            _view.OnPlayClicked += View_OnPlayClicked;
            _view.OnExitClicked += View_OnExitClicked;
            _view.OnSettingsChanged += View_OnSettingsChanged;

            _viewModel = new MainMenuHudModel
            {
                SettingsModel = new SettingsHudModel
                {
                    IsWebPlatform = _settingsManager.IsWebPlatform(),
                    Settings = _gameModel.Settings,
                },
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
            _view.OnSettingsChanged -= View_OnSettingsChanged;
        }

        private void LocalizationManager_OnLanguageChanged()
        {
            PopulateLocalizedText();
        }

        private void View_OnPlayClicked()
        {
            _gameStateManager.SwitchToState(new MB_GameplayState());
        }

        private void View_OnExitClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            UnityEngine.Application.Quit();
#endif
        }

        private void View_OnSettingsChanged()
        {
            _settingsManager.Apply();

            _gameModel.Save();
        }

        private void PopulateLocalizedText()
        {
            _viewModel.SetChanged();
        }
    }
}
