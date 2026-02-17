using System;
using Core;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class ShopCardViewModel : Observable
{
    public int Index;
    public CardViewModel CardModel;
    public int Price;
    public bool EnoughMoney;
}

public sealed class ShopCardViewUGUI : BehaviourWithModel<ShopCardViewModel>
{
    public event Action<int> OnPurchaseButtonClicked;

    [SerializeField]
    private Button _btnPurchase;

    [SerializeField]
    private Text _txtPrice;

    [SerializeField]
    private CardViewUGUI _card;

    protected override void OnEnable()
    {
        _btnPurchase.onClick.AddListener(ButtonPurchaseClickHandler);
    }

    protected override void OnDisable()
    {
        _btnPurchase.onClick.RemoveListener(ButtonPurchaseClickHandler);
    }

    protected override void OnModelChanged(ShopCardViewModel model)
    {
        var active = model.CardModel != null;

        if (model.CardModel != null)
        {
            _card.Model = model.CardModel;
        }

        _card.gameObject.SetActive(active);
        _btnPurchase.gameObject.SetActive(active);

        _txtPrice.text = string.Format("{0}", model.Price);
        _txtPrice.color = model.EnoughMoney ? Color.black : Color.red;
    }

    private void ButtonPurchaseClickHandler()
    {
        OnPurchaseButtonClicked.SafeInvoke(Model.Index);
    }
}
