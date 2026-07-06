using System;
using Game.UI.Hud;
using UnityEngine;
using UnityEngine.UI;

namespace MayansBane.UI
{
    public class GameplayHudViewUGUI : BaseHudWithModel<GameplayHudModel>, IGameplayHudView
    {
        public event Action OnMenuClicked;

        [SerializeField]
        private Button _btnMenu;

        protected override void OnEnable()
        {
            _btnMenu.onClick.AddListener(OnMenuButtonClicked);
        }

        protected override void OnDisable()
        {
            _btnMenu.onClick.RemoveListener(OnMenuButtonClicked);
        }

        protected override void OnModelChanged(GameplayHudModel model)
        {
            //
        }

        private void OnMenuButtonClicked()
        {
            OnMenuClicked.SafeInvoke();
        }
    }
}
