using System.Collections.Generic;
using Core;
using UnityEngine;

public sealed class ProducableCardsCollectionModel : Observable
{
    public List<CardViewModel> CardModels;
}

public sealed class ProducableCardsCollectionViewUGUI
    : BehaviourWithModel<ProducableCardsCollectionModel>
{
    [SerializeField]
    private Transform _parent;

    [SerializeField]
    private CardViewUGUI _prefab;

    protected override void OnModelChanged(ProducableCardsCollectionModel model)
    {
        _parent.DestroyChildrens();

        for (int i = 0; i < model.CardModels.Count; i++)
        {
            var item = Instantiate(_prefab, _parent);
            item.Model = model.CardModels[i];

            var draggable = item.gameObject.AddComponent<DraggableCard>();
            draggable.Setup();
            draggable.Collection = DraggableCard.CollectionType.Producable;

            var pos = Vector2.zero;
            pos.y = i * GameTableHudViewUGUI.kCardStackVerticalOffet;

            var rt = item.transform as RectTransform;
            rt.anchoredPosition = pos;
        }
    }
}
