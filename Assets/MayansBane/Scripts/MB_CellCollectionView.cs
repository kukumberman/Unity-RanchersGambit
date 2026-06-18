using System;
using Core;
using UnityEngine;

namespace MayansBane
{
    public sealed class MB_CellCollectionModel : Observable
    {
        public MB_CellItemModel[] ItemModels;
    }

    public sealed class MB_CellCollectionView : BehaviourWithModel<MB_CellCollectionModel>
    {
        public event Action<MB_CellItemView> OnCellClicked;
        public event Action<MB_CellItemView> OnCellMouseEnter;
        public event Action<MB_CellItemView> OnCellMouseExit;

        [SerializeField]
        private MB_CellItemView _prefab;

        [SerializeField]
        private Transform _parent;

        [SerializeField]
        private Sprite[] _cellSprites;

        [SerializeField]
        private Sprite[] _cellSpritesNew;

        [SerializeField]
        private bool _useNewSprites;

        protected override void OnModelChanged(MB_CellCollectionModel model)
        {
            _parent.DestroyChildrens();

            var array = _useNewSprites ? _cellSpritesNew : _cellSprites;

            for (int i = 0; i < model.ItemModels.Length; i++)
            {
                var itemModel = model.ItemModels[i];
                itemModel.CellSprite = array[itemModel.Index];

                var item = Instantiate(_prefab, _parent);

                item.OnClick += Item_OnClick;
                item.OnMouseEnter += Item_OnMouseEnter;
                item.OnMouseExit += Item_OnMouseExit;

                item.Model = itemModel;
            }
        }

        private void Item_OnClick(MB_CellItemView item)
        {
            OnCellClicked.SafeInvoke(item);
        }

        private void Item_OnMouseEnter(MB_CellItemView item)
        {
            OnCellMouseEnter.SafeInvoke(item);
        }

        private void Item_OnMouseExit(MB_CellItemView item)
        {
            OnCellMouseExit.SafeInvoke(item);
        }
    }
}
