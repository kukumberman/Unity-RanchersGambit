using System;
using Core;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class CardViewModel : Observable
{
    public Guid Guid;
    public string Name;
    public string Description;
    public Sprite Sprite;
}

public sealed class CardViewUGUI : BehaviourWithModel<CardViewModel>
{
    [SerializeField]
    private Text _txtName;

    [SerializeField]
    private Text _txtDescription;

    [SerializeField]
    private Image _img;

    public Guid Guid => Model.Guid;

    protected override void OnModelChanged(CardViewModel model)
    {
        _txtName.text = model.Name;
        _txtDescription.text = model.Description;
        _img.sprite = model.Sprite;
    }
}
