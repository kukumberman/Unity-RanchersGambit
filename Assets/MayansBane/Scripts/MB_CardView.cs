using System;
using Core;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

namespace MayansBane
{
    public sealed class MB_CardViewModel : Observable
    {
        public struct SplineTransform
        {
            public Vector3 Position;
            public Quaternion Rotation;
        }

        public MB_ActorType Actor;
        public int Index;
        public Sprite Sprite;
        public string Name;
        public Color NameTextColor;
        public MB_DynamicCard DynamicCard;
        public bool IsHovering;
        public bool IsSelected;
        public SplineTransform Spline;
    }

    public sealed class MB_CardView : BehaviourWithModel<MB_CardViewModel>
    {
        [SerializeField]
        private int _verticalOffsetPx = 50;

        [SerializeField]
        private int _verticalOffsetPxWhenSelected = 50;

        [SerializeField]
        private Transform _arrowStartPoint;

        [SerializeField]
        private Image _img;

        [SerializeField]
        private Text _txtName;

        private Sequence _enterTween;
        private Sequence _exitTween;

        private TweenSettings _tweenSettings;

        public int Index => Model.Index;

        public MB_CardViewModel ModelRef => Model;

        public Vector3 ArrowStartPosition => _arrowStartPoint.position;

        private void Awake()
        {
            _tweenSettings = FindFirstObjectByType<MB_GameplayView>()._cardTweenSettings;
        }

        protected override void OnModelChanged(MB_CardViewModel model)
        {
            _img.sprite = model.Sprite;
            _txtName.text = model.Name;
            _txtName.color = model.NameTextColor;
        }

        public void MoveOnSpline()
        {
            Sequence
                .Create()
                .Group(TweenPosition(Model.IsHovering))
                .Group(TweenRotation(Model.IsHovering));
        }

        public void OnPointerEnter()
        {
            transform.SetAsLastSibling();

            if (_exitTween.isAlive)
            {
                _exitTween.Stop();
            }

            _enterTween = Sequence
                .Create()
                .Group(TweenPosition(true))
                .Group(TweenRotation(true))
                .Group(TweenScale(true));
        }

        public void OnPointerExit()
        {
            transform.SetSiblingIndex(Model.Index);

            if (_enterTween.isAlive)
            {
                _enterTween.Stop();
            }

            _exitTween = Sequence
                .Create()
                .Group(TweenPosition(false))
                .Group(TweenRotation(false))
                .Group(TweenScale(false));
        }

        private Tween TweenPosition(bool isHovering)
        {
            var target = Model.Spline.Position;

            if (isHovering)
            {
                var axis = Model.Actor == MB_ActorType.Player ? Vector3.up : Vector3.down;
                var amount = Model.IsSelected ? _verticalOffsetPxWhenSelected : _verticalOffsetPx;
                target += axis * amount;
            }

            return Tween.Position(transform, target, _tweenSettings.Duration, _tweenSettings.Ease);
        }

        private Tween TweenRotation(bool isHovering)
        {
            var rotatation =
                Model.Actor == MB_ActorType.Player
                    ? Quaternion.identity
                    : Quaternion.AngleAxis(180, Vector3.forward);

            var target = isHovering ? rotatation : Model.Spline.Rotation;

            return Tween.Rotation(
                transform,
                transform.eulerAngles,
                target.eulerAngles,
                _tweenSettings.Duration,
                _tweenSettings.Ease
            );
        }

        private Tween TweenScale(bool isHovering)
        {
            var target = isHovering ? _tweenSettings.ScaleMultiplier : 1f;

            return Tween.Scale(transform, target, _tweenSettings.Duration, _tweenSettings.Ease);
        }

        [Serializable]
        public sealed class TweenSettings
        {
            public float Duration;
            public float ScaleMultiplier;
            public Ease Ease;
        }
    }
}
