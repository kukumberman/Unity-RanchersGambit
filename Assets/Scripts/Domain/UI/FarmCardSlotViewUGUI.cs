using System.Collections.Generic;
using Core;
using UnityEngine;

public sealed class FarmCardSlotModel : Observable
{
    public CardViewUGUI CardPrefab;

    public int Index;
    public List<CardViewModel> CardModels;
}

public sealed class FarmCardSlotViewUGUI : BehaviourWithModel<FarmCardSlotModel>
{
    [SerializeField]
    private Transform _content;

    [SerializeField]
    private DropToFarm _dropReceiver;

    private List<CardViewUGUI> _cards = new();

    private RectTransform _drop;

    private void Awake()
    {
        _drop = _dropReceiver.transform as RectTransform;
    }

    protected override void OnModelChanged(FarmCardSlotModel model)
    {
        _content.DestroyChildrens();

        _cards.Clear();

        for (int i = 0; i < Model.CardModels.Count; i++)
        {
            var item = Instantiate(Model.CardPrefab, _content);

            var draggable = item.gameObject.AddComponent<DraggableCard>();
            draggable.Setup();
            draggable.Collection = DraggableCard.CollectionType.Farm;

            item.Model = Model.CardModels[i];

            var pos = Vector2.zero;
            pos.y = i * GameTableHudViewUGUI.kCardStackVerticalOffet;

            var rt = item.transform as RectTransform;
            rt.anchoredPosition = pos;

            _cards.Add(item);
        }

        _dropReceiver.SlotIndex = Model.Index;

        RefreshDropSize();
    }

    private void RefreshDropSize()
    {
        var padding = new Vector2(10, 10);

        if (_cards.Count == 0)
        {
            _drop.localPosition = Vector3.zero;
            _drop.sizeDelta = (transform as RectTransform).sizeDelta + padding;

            return;
        }

        var firstChild = _cards[0].transform as RectTransform;
        var lastChild = _cards[_cards.Count - 1].transform as RectTransform;

        var bounds = new Bounds();
        bounds.Encapsulate(new Bounds(firstChild.localPosition, firstChild.rect.size));
        bounds.Encapsulate(new Bounds(lastChild.localPosition, lastChild.rect.size));

        _drop.localPosition = bounds.center;
        _drop.sizeDelta = (Vector2)bounds.size + padding;
    }
}
