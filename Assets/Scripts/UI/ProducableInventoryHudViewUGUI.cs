using System;
using Game.UI.Hud;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class ProducableInventoryHudViewUGUI
    : BaseHudWithModel<ProducableInventoryHudModel>,
        IProducableInventoryHudView
{
    public event Action OnCloseButtonClicked;
    public event Action<ProducableCardSlotViewUGUI> OnSellButtonClicked;
    public event Action<ProducableCardSlotViewUGUI> OnAddButtonClicked;
    public event Action<ProducableCardSlotViewUGUI> OnRemoveButtonClicked;

    [SerializeField]
    private ProducableCardSlotViewUGUI _prefab;

    [SerializeField]
    private Transform _collectionParent;

    [SerializeField]
    private Text _txtSellProfit;

    [SerializeField]
    private Button _btnClose;

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHandler);
    }

    protected override void OnDisable()
    {
        _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
    }

    protected override void OnModelChanged(ProducableInventoryHudModel model)
    {
        _txtSellProfit.text = string.Format("Sell Profit: {0}", model.SellProfit);

        _collectionParent.DestroyChildrens();

        for (int i = 0; i < model.SlotModels.Length; i++)
        {
            var item = Instantiate(_prefab, _collectionParent);

            item.Model = model.SlotModels[i];

            item.OnSellButtonClicked += Item_OnSellButtonClicked;
            item.OnAddButtonClicked += Item_OnAddButtonClicked;
            item.OnRemoveButtonClicked += Item_OnRemoveButtonClicked;
        }
    }

    private void ButtonCloseClickHandler()
    {
        OnCloseButtonClicked.SafeInvoke();
    }

    private void Item_OnSellButtonClicked(ProducableCardSlotViewUGUI slot)
    {
        throw new NotImplementedException();
    }

    private void Item_OnAddButtonClicked(ProducableCardSlotViewUGUI slot)
    {
        throw new NotImplementedException();
    }

    private void Item_OnRemoveButtonClicked(ProducableCardSlotViewUGUI slot)
    {
        throw new NotImplementedException();
    }
}
