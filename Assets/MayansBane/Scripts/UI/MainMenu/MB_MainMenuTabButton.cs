using System;
using Core;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

namespace MayansBane.UI
{
    public sealed class MB_MainMenuTabButtonModel : Observable
    {
        public string Text;
        public bool IsSelected;
        public MB_TabGroupType TabType;
    }

    public sealed class MB_MainMenuTabButton : BehaviourWithModel<MB_MainMenuTabButtonModel>
    {
        public event Action<MB_MainMenuTabButton> OnClick;

        [SerializeField]
        private Button _btn;

        [SerializeField]
        private Text _txt;

        public MB_TabGroupType TabType => Model.TabType;

        protected override void OnEnable()
        {
            _btn.onClick.AddListener(ButtonClickHandler);
        }

        protected override void OnDisable()
        {
            _btn.onClick.RemoveListener(ButtonClickHandler);
        }

        protected override void OnModelChanged(MB_MainMenuTabButtonModel model)
        {
            _txt.text = model.Text;

            _txt.fontStyle = model.IsSelected
                ? TMPro.FontStyles.Underline
                : TMPro.FontStyles.Normal;
        }

        private void ButtonClickHandler()
        {
            OnClick.SafeInvoke(this);
        }
    }
}
