using System;
using UnityEngine;
using UnityEngine.UI;

namespace MayansBane.UI
{
    public sealed class MB_MainMenuTabGroupView : MonoBehaviour
    {
        public event Action OnCloseClicked;

        [SerializeField]
        private Button _btnClose;

        [SerializeField]
        private MB_MainMenuTabContent[] _tabs;

        [SerializeField]
        private MB_MainMenuTabButton _tabButtonPrefab;

        [SerializeField]
        private Transform _buttonsParent;

        private MB_MainMenuTabButtonModel[] _buttonModels;

        private void Awake()
        {
            Setup();
        }

        private void OnEnable()
        {
            _btnClose.onClick.AddListener(OnCloseButtonClicked);
        }

        private void OnDisable()
        {
            _btnClose.onClick.RemoveListener(OnCloseButtonClicked);
        }

        private void OnCloseButtonClicked()
        {
            OnCloseClicked.SafeInvoke();
        }

        private void Setup()
        {
            _buttonsParent.DestroyChildrens();

            _buttonModels = new MB_MainMenuTabButtonModel[_tabs.Length];

            for (int i = 0; i < _tabs.Length; i++)
            {
                var tabType = _tabs[i].TabType;

                var btn = Instantiate(_tabButtonPrefab, _buttonsParent);
                btn.OnClick += Btn_OnClick;

                var model = new MB_MainMenuTabButtonModel
                {
                    IsSelected = false,
                    TabType = tabType,
                    Text = tabType.ToString(),
                };

                _buttonModels[i] = model;
                btn.Model = model;
            }
        }

        private void Btn_OnClick(MB_MainMenuTabButton sender)
        {
            ShowTab(sender.TabType);
        }

        public void ShowTab(MB_TabGroupType tabType)
        {
            for (int i = 0; i < _tabs.Length; i++)
            {
                var tab = _tabs[i];

                var active = tab.TabType == tabType;

                tab.gameObject.SetActive(active);
            }

            for (int i = 0; i < _buttonModels.Length; i++)
            {
                var model = _buttonModels[i];
                model.IsSelected = model.TabType == tabType;
                model.SetChanged();
            }
        }
    }

    public enum MB_TabGroupType
    {
        Settings,
        Credits,
        Rules,
    }
}
