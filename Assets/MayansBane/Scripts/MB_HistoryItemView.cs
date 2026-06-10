using Core;
using UnityEngine;
using UnityEngine.UI;

namespace MayansBane
{
    public sealed class MB_HistoryItemModel : Observable
    {
        public Sprite IconSprite;
        public Color IconColor;
    }

    public sealed class MB_HistoryItemView : BehaviourWithModel<MB_HistoryItemModel>
    {
        [SerializeField]
        private Image _imgIcon;

        protected override void OnModelChanged(MB_HistoryItemModel model)
        {
            _imgIcon.gameObject.SetActive(model.IconSprite != null);

            _imgIcon.sprite = model.IconSprite;
            _imgIcon.color = model.IconColor;
        }
    }
}
