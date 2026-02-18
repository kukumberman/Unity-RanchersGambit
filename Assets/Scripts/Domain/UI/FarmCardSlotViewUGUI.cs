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

    private List<CardViewUGUI> _cards = new();

    private DropToFarm _dropReceiver;

    protected override void OnModelChanged(FarmCardSlotModel model)
    {
        _content.DestroyChildrens();

        _cards.Clear();

        for (int i = 0; i < Model.CardModels.Count; i++)
        {
            var item = Instantiate(Model.CardPrefab, _content);

            item.Model = Model.CardModels[i];

            var pos = Vector2.zero;
            pos.y = i * GameTableHudViewUGUI.kCardStackVerticalOffet;

            var rt = item.transform as RectTransform;
            rt.anchoredPosition = pos;

            _cards.Add(item);
        }

        var dropTarget =
            Model.CardModels.Count == 0 ? gameObject : _cards[_cards.Count - 1].gameObject;

        if (_dropReceiver != null)
        {
            Destroy(_dropReceiver);
        }

        _dropReceiver = dropTarget.AddComponent<DropToFarm>();
        _dropReceiver.SlotIndex = Model.Index;
    }
}
