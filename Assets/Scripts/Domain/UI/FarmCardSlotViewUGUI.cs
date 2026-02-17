using Core;
using UnityEngine;

public sealed class FarmCardSlotModel : Observable
{
    public int Index;
    public CardViewModel CardModel;
}

public sealed class FarmCardSlotViewUGUI : BehaviourWithModel<FarmCardSlotModel>
{
    [SerializeField]
    private Transform _content;

    protected override void OnModelChanged(FarmCardSlotModel model)
    {
        _content.DestroyChildrens();
    }
}
