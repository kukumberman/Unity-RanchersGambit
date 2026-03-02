using System;
using System.Collections.Generic;
using Core;
using UnityEngine;
using UnityEngine.UI;

public sealed class LuckyCardsCollectionModel : Observable
{
    public bool LuckyCardsContainsDuplicates;
    public List<CardViewModel> CardModels;
}

public sealed class LuckyCardsCollectionViewUGUI : BehaviourWithModel<LuckyCardsCollectionModel>
{
    public event Action OnSeekButtonClicked;
    public event Action OnSaveButtonClicked;

    [SerializeField]
    private Button _btnSeek;

    [SerializeField]
    private Button _btnSave;

    [SerializeField]
    private GameObject _luckyFailNotification;

    [SerializeField]
    private Transform _parent;

    [SerializeField]
    private CardViewUGUI _prefab;

    [SerializeField]
    private float _scaleMultiplier = 2f;

    protected override void OnEnable()
    {
        _btnSeek.onClick.AddListener(ButtonSeekClickHandler);
        _btnSave.onClick.AddListener(ButtonSaveClickHandler);
    }

    protected override void OnDisable()
    {
        _btnSeek.onClick.RemoveListener(ButtonSeekClickHandler);
        _btnSave.onClick.RemoveListener(ButtonSaveClickHandler);
    }

    protected override void OnModelChanged(LuckyCardsCollectionModel model)
    {
        _btnSave.gameObject.SetActive(
            Model.CardModels.Count > 0 && !Model.LuckyCardsContainsDuplicates
        );

        _luckyFailNotification.SetActive(Model.LuckyCardsContainsDuplicates);
        _btnSeek.gameObject.SetActive(!Model.LuckyCardsContainsDuplicates);

        _parent.DestroyChildrens();

        for (int i = 0; i < Model.CardModels.Count; i++)
        {
            var item = Instantiate(_prefab, _parent);

            item.Model = Model.CardModels[i];

            var rt = item.transform as RectTransform;
            rt.localScale = new Vector3(_scaleMultiplier, _scaleMultiplier, 1f);
        }
    }

    private void ButtonSeekClickHandler()
    {
        OnSeekButtonClicked.SafeInvoke();
    }

    private void ButtonSaveClickHandler()
    {
        OnSaveButtonClicked.SafeInvoke();
    }
}
