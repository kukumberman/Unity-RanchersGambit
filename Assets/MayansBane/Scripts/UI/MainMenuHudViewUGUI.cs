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

        [SerializeField]
        private Button _btnPlay;

        [SerializeField]
        private Button _btnExit;

        protected override void OnEnable()
        {
            _btnPlay.onClick.AddListener(OnPlayButtonClicked);
            _btnExit.onClick.AddListener(OnExitButtonClicked);
        }

        protected override void OnDisable()
        {
            _btnPlay.onClick.RemoveListener(OnPlayButtonClicked);
            _btnExit.onClick.RemoveListener(OnExitButtonClicked);
        }

        protected override void OnModelChanged(MainMenuHudModel model)
        {
            //
        }

        private void OnPlayButtonClicked()
        {
            OnPlayClicked.SafeInvoke();
        }

        private void OnExitButtonClicked()
        {
            OnExitClicked.SafeInvoke();
        }
    }
}
