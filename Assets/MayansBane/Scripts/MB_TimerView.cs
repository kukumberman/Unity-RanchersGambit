using System;
using Core;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

namespace MayansBane
{
    public sealed class MB_TimerModel : Observable
    {
        public MB_ActorType CurrentActor;
        public int SecondsLeft;
    }

    public sealed class MB_TimerView : BehaviourWithModel<MB_TimerModel>
    {
        public event Action OnEndTurnClicked;

        [SerializeField]
        private Text _txtTimer;

        [SerializeField]
        private Button _btnEndTurn;

        public MB_TimerModel ModelRef => Model;

        protected override void OnEnable()
        {
            _btnEndTurn.onClick.AddListener(EndTurnButtonClickHandler);
        }

        protected override void OnDisable()
        {
            _btnEndTurn.onClick.RemoveListener(EndTurnButtonClickHandler);
        }

        protected override void OnModelChanged(MB_TimerModel model)
        {
            var ts = TimeSpan.FromSeconds(model.SecondsLeft);
            var formatted = ts.ToString(@"mm\:ss");
            _txtTimer.text = formatted;

            _btnEndTurn.gameObject.SetActive(model.CurrentActor == MB_ActorType.Player);
        }

        private void EndTurnButtonClickHandler()
        {
            OnEndTurnClicked.SafeInvoke();
        }
    }
}
