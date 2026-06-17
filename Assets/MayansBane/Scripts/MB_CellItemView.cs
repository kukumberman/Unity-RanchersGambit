using System;
using System.Collections;
using Core;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MayansBane
{
    public sealed class MB_CellItemModel : Observable
    {
        public int Index;
        public Sprite CellSprite;
        public Sprite IconSprite;
        public Sprite IconShadowSprite;
        public Color IconColor;
        public bool IsHovering;
        public MB_GameTableService.Cell.State State;
    }

    public sealed class MB_CellItemView
        : BehaviourWithModel<MB_CellItemModel>,
            IPointerEnterHandler,
            IPointerExitHandler
    {
        public event Action<MB_CellItemView> OnClick;
        public event Action<MB_CellItemView> OnMouseEnter;
        public event Action<MB_CellItemView> OnMouseExit;

        [SerializeField]
        private Button _btn;

        [SerializeField]
        private Image _img;

        [SerializeField]
        private Image _imgIcon;

        [SerializeField]
        private Image _imgIconShadow;

        [SerializeField]
        private CanvasGroup _canvasGroup;

        [SerializeField]
        private TweenSettings _tweenSettings;

        [SerializeField]
        private GameObject _particlePrefab;

        public int Index => Model.Index;

        protected override void OnEnable()
        {
            _btn.onClick.AddListener(ButtonClickHandler);
        }

        protected override void OnDisable()
        {
            _btn.onClick.RemoveListener(ButtonClickHandler);
        }

        protected override void OnModelChanged(MB_CellItemModel model)
        {
            _img.sprite = model.CellSprite;

            var notEmpty = model.IconSprite != null;

            _img.color = model.IsHovering ? (notEmpty ? Color.red : Color.green) : Color.white;

            var activeStateBefore = _imgIcon.gameObject.activeSelf;
            var activeStateAfter = notEmpty;
            var activeStateChanged = activeStateAfter != activeStateBefore;

            if (activeStateChanged && notEmpty)
            {
                _imgIcon.color = model.IconColor;

                _canvasGroup.alpha = 0;

                Tween.Alpha(_canvasGroup, new TweenSettings<float>(0, 1, _tweenSettings));

                StartCoroutine(SpawnParticleCoroutine());
            }

            _imgIcon.gameObject.SetActive(notEmpty);
            _imgIconShadow.gameObject.SetActive(notEmpty);

            if (notEmpty)
            {
                _imgIcon.sprite = model.IconSprite;
                _imgIconShadow.sprite = model.IconShadowSprite;
            }
        }

        private void ButtonClickHandler()
        {
            if (!IsDynamic())
            {
                return;
            }

            OnClick.SafeInvoke(this);
        }

        void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
        {
            if (!IsDynamic())
            {
                return;
            }

            OnMouseEnter.SafeInvoke(this);
        }

        void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
        {
            if (!IsDynamic())
            {
                return;
            }

            OnMouseExit.SafeInvoke(this);
        }

        private IEnumerator SpawnParticleCoroutine()
        {
            var instance = Instantiate(_particlePrefab, transform);

            Destroy(instance, 2f);

            yield return null;
        }

        private bool IsDynamic()
        {
            return Model.State == MB_GameTableService.Cell.State.Default;
        }
    }
}
