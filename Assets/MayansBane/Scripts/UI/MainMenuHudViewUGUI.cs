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
        private Button _btnRules;

        [SerializeField]
        private Button _btnCredits;

        [SerializeField]
        private Button _btnExit;

        [Header("Other")]
        [SerializeField]
        private SettingsHudViewUGUI _settingsView;

        [SerializeField]
        private MB_MainMenuTabGroupView _tabGroup;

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
            HideTabs();
        }

        protected override void OnEnable()
        {
            _btnPlay.onClick.AddListener(OnPlayButtonClicked);
            _btnSettings.onClick.AddListener(OnSettingsButtonClicked);
            _btnCredits.onClick.AddListener(OnCreditsButtonClicked);
            _btnRules.onClick.AddListener(OnRulesButtonClicked);
            _btnExit.onClick.AddListener(OnExitButtonClicked);

            _tabGroup.OnCloseClicked += TabGroup_OnCloseClicked;
            _settingsView.OnChanged += SettingsView_OnChanged;
        }

        protected override void OnDisable()
        {
            _btnPlay.onClick.RemoveListener(OnPlayButtonClicked);
            _btnSettings.onClick.RemoveListener(OnSettingsButtonClicked);
            _btnCredits.onClick.RemoveListener(OnCreditsButtonClicked);
            _btnRules.onClick.RemoveListener(OnRulesButtonClicked);
            _btnExit.onClick.RemoveListener(OnExitButtonClicked);

            _tabGroup.OnCloseClicked -= TabGroup_OnCloseClicked;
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
            ShowTab(MB_TabGroupType.Settings);
        }

        private void OnCreditsButtonClicked()
        {
            ShowTab(MB_TabGroupType.Credits);
        }

        private void OnRulesButtonClicked()
        {
            ShowTab(MB_TabGroupType.Rules);
        }

        private void OnExitButtonClicked()
        {
            OnExitClicked.SafeInvoke();
        }

        private void TabGroup_OnCloseClicked()
        {
            HideTabs();
        }

        private void SettingsView_OnChanged()
        {
            OnSettingsChanged.SafeInvoke();
        }

        private void ShowTab(MB_TabGroupType tabType)
        {
            _tabGroup.gameObject.SetActive(true);
            _tabGroup.ShowTab(tabType);
        }

        private void HideTabs()
        {
            _tabGroup.gameObject.SetActive(false);
        }
    }
}
