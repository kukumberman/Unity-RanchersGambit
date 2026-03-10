using System;
using Core;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class ProducableCardSlotModel : Observable
{
    public int Index;
    public CardViewModel CardModel;
    public int CurrentAmount;
    public int MaxAmount;
    public int Profit;
}

public sealed class ProducableCardSlotViewUGUI : BehaviourWithModel<ProducableCardSlotModel>
{
    public event Action<ProducableCardSlotViewUGUI> OnSellButtonClicked;
    public event Action<ProducableCardSlotViewUGUI> OnAddButtonClicked;
    public event Action<ProducableCardSlotViewUGUI> OnRemoveButtonClicked;

    [SerializeField]
    private CardViewUGUI _cardView;

    [SerializeField]
    private Text _txtAmount;

    [SerializeField]
    private Text _txtProfit;

    [SerializeField]
    private Button _btnSell;

    [SerializeField]
    private Button _btnAdd;

    [SerializeField]
    private Button _btnRemove;

    protected override void OnEnable()
    {
        _btnSell.onClick.AddListener(ButtonSellClickHandler);
        _btnAdd.onClick.AddListener(ButtonAddClickHandler);
        _btnRemove.onClick.AddListener(ButtonRemoveClickHandler);
    }

    protected override void OnDisable()
    {
        _btnSell.onClick.RemoveListener(ButtonSellClickHandler);
        _btnAdd.onClick.RemoveListener(ButtonAddClickHandler);
        _btnRemove.onClick.RemoveListener(ButtonRemoveClickHandler);
    }

    protected override void OnApplyModel(ProducableCardSlotModel model)
    {
        if (model == null)
        {
            return;
        }

        _cardView.Model = model.CardModel;
    }

    protected override void OnModelChanged(ProducableCardSlotModel model)
    {
        _txtAmount.text = string.Format("{0} / {1}", model.CurrentAmount, model.MaxAmount);
        _txtProfit.text = string.Format("+{0}", model.Profit);
    }

    private void ButtonSellClickHandler()
    {
        OnSellButtonClicked.SafeInvoke(this);
    }

    private void ButtonAddClickHandler()
    {
        OnAddButtonClicked.SafeInvoke(this);
    }

    private void ButtonRemoveClickHandler()
    {
        OnRemoveButtonClicked.SafeInvoke(this);
    }
}
