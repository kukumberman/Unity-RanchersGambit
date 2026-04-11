using System.Collections.Generic;
using Core;
using UnityEngine;

namespace MayansBane
{
    public sealed class MB_HistoryCollectionModel : Observable
    {
        public List<MB_HistoryItemModel> ItemModels;
    }

    public sealed class MB_HistoryCollectionView : BehaviourWithModel<MB_HistoryCollectionModel>
    {
        [SerializeField]
        private MB_HistoryItemView _itemPrefab;

        [SerializeField]
        private Transform _parent;

        [SerializeField]
        private int _maxCount;

        public int MaxCount => _maxCount;

        protected override void OnModelChanged(MB_HistoryCollectionModel model)
        {
            _parent.DestroyChildrens();

            for (int i = 0; i < model.ItemModels.Count; i++)
            {
                var item = Instantiate(_itemPrefab, _parent);

                item.Model = model.ItemModels[i];
            }
        }
    }
}
