using System;
using Core;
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
        public bool IsHovering;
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

            _imgIcon.gameObject.SetActive(notEmpty);

            if (notEmpty)
            {
                _imgIcon.sprite = model.IconSprite;
            }
        }

        private void ButtonClickHandler()
        {
            OnClick.SafeInvoke(this);
        }

        void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
        {
            OnMouseEnter.SafeInvoke(this);
        }

        void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
        {
            OnMouseExit.SafeInvoke(this);
        }
    }
}
