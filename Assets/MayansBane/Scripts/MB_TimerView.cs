using System;
using Core;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

namespace MayansBane
{
    public sealed class MB_TimerModel : Observable
    {
        public bool IsPlayedUsedCard;
        public MB_ActorType CurrentActor;
        public int SecondsLeft;
    }

    public sealed class MB_TimerView : BehaviourWithModel<MB_TimerModel>
    {
        public event Action OnEndTurnClicked;

        [SerializeField]
        private bool _useSimpleFormat;

        [SerializeField]
        private Text _txtTimer;

        [SerializeField]
        private Button _btnEndTurn;

        [SerializeField]
        private Image _imgHighlight;

        [SerializeField]
        private Sprite _spriteRed,
            _spriteYellow,
            _spriteGreen;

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

            var simpleText = string.Format("{0}", model.SecondsLeft);
            _txtTimer.text = _useSimpleFormat ? simpleText : formatted;

            var btnVisible = model.CurrentActor == MB_ActorType.Player;
            btnVisible &= model.IsPlayedUsedCard;

            _imgHighlight.sprite = GetHighlightSprite();

            _btnEndTurn.enabled = btnVisible;
        }

        private void EndTurnButtonClickHandler()
        {
            OnEndTurnClicked.SafeInvoke();
        }

        private Sprite GetHighlightSprite()
        {
            if (Model.CurrentActor == MB_ActorType.Player)
            {
                return Model.IsPlayedUsedCard ? _spriteGreen : _spriteYellow;
            }
            else
            {
                return _spriteRed;
            }
        }
    }
}
