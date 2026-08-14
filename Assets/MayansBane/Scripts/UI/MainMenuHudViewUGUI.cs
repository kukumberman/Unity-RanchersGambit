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
        public event Action OnSettingsChanged;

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

        [SerializeField]
        private GameObject _menuPanel;

        [SerializeField]
        private Image _imgBlack;

        [SerializeField]
        private GameObject[] _buttons;

        public GameObject MenuPanel => _menuPanel;

        public Image ImageBlack => _imgBlack;

        public GameObject[] Buttons => _buttons;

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
            _settingsView.OnChanged += SettingsView_OnChanged;
        }

        protected override void OnDisable()
        {
            _btnPlay.onClick.RemoveListener(OnPlayButtonClicked);
            _btnSettings.onClick.RemoveListener(OnSettingsButtonClicked);
            _btnExit.onClick.RemoveListener(OnExitButtonClicked);

            _settingsView.OnCloseClicked -= SettingsView_OnCloseClicked;
            _settingsView.OnChanged -= SettingsView_OnChanged;
        }

        protected override void OnApplyModel(MainMenuHudModel model)
        {
            _settingsView.Model = model.SettingsModel;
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

        private void SettingsView_OnChanged()
        {
            OnSettingsChanged.SafeInvoke();
        }
    }
}
