using System;
using Game.UI.Hud;
using UnityEngine;
using UnityEngine.UI;

namespace MayansBane.UI
{
    public class MainMenuHudViewUGUI : BaseHudWithModel<MainMenuHudModel>, IMainMenuHudView
    {
        public event Action OnPlayClicked;
        public event Action OnExitClicked;

        [Header("Buttons")]
        [SerializeField]
        private Button _btnPlay;

        [SerializeField]
        private Button _btnSettings;

        [SerializeField]
        private Button _btnExit;

        [Header("Other")]
        [SerializeField]
        private SettingsHudViewUGUI _settingsView;

        private void Awake()
        {
            _settingsView.gameObject.SetActive(false);
        }

        protected override void OnEnable()
        {
            _btnPlay.onClick.AddListener(OnPlayButtonClicked);
            _btnSettings.onClick.AddListener(OnSettingsButtonClicked);
            _btnExit.onClick.AddListener(OnExitButtonClicked);

            _settingsView.OnCloseClicked += SettingsView_OnCloseClicked;
        }

        protected override void OnDisable()
        {
            _btnPlay.onClick.RemoveListener(OnPlayButtonClicked);
            _btnSettings.onClick.RemoveListener(OnSettingsButtonClicked);
            _btnExit.onClick.RemoveListener(OnExitButtonClicked);

            _settingsView.OnCloseClicked -= SettingsView_OnCloseClicked;
        }

        protected override void OnModelChanged(MainMenuHudModel model)
        {
            //
        }

        private void OnPlayButtonClicked()
        {
            OnPlayClicked.SafeInvoke();
        }

        private void OnSettingsButtonClicked()
        {
            _settingsView.gameObject.SetActive(true);
        }

        private void OnExitButtonClicked()
        {
            OnExitClicked.SafeInvoke();
        }

        private void SettingsView_OnCloseClicked()
        {
            _settingsView.gameObject.SetActive(false);
        }
    }
}
