using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

namespace MayansBane.UI
{
    public sealed class SettingsWidgetCarousel : SettingsBaseWidget
    {
        public event Action<SettingsWidgetCarousel> OnValueChanged;

        [SerializeField]
        private Button _btnPrev;

        [SerializeField]
        private Button _btnNext;

        [SerializeField]
        private Text _txtSelected;

        private string[] _items;

        private int _selectedIndex;

        public int Value
        {
            get => _selectedIndex;
        }

        private void OnEnable()
        {
            _btnPrev.onClick.AddListener(OnPrevButtonClicked);
            _btnNext.onClick.AddListener(OnNextButtonClicked);
        }

        private void OnDisable()
        {
            _btnPrev.onClick.RemoveListener(OnPrevButtonClicked);
            _btnNext.onClick.RemoveListener(OnNextButtonClicked);
        }

        public void SetItems(IReadOnlyList<string> items)
        {
            _items = items.ToArray();

            var many = _items.Length > 1;
            _btnPrev.gameObject.SetActive(many);
            _btnNext.gameObject.SetActive(many);

            UpdateSelectedText();
        }

        public void SetValueWithoutNotify(int value)
        {
            _selectedIndex = value;

            _selectedIndex = Mathf.Clamp(_selectedIndex, 0, _items.Length - 1);

            UpdateSelectedText();
        }

        private void OnPrevButtonClicked()
        {
            ChangeIndexInDirection(-1);
        }

        private void OnNextButtonClicked()
        {
            ChangeIndexInDirection(1);
        }

        private void ChangeIndexInDirection(int dir)
        {
            if (_items == null || _items.Length == 0)
            {
                Debug.LogWarning("no items in SettingsWidgetCarousel", gameObject);
                return;
            }

            var total = _items.Length;

            if (_selectedIndex + dir >= total)
            {
                SetValue(0);
            }
            else if (_selectedIndex + dir < 0)
            {
                SetValue(total - 1);
            }
            else
            {
                SetValue(_selectedIndex + dir);
            }
        }

        private void UpdateSelectedText()
        {
            _txtSelected.text = _items[_selectedIndex];
        }

        private void SetValue(int value)
        {
            SetValueWithoutNotify(value);

            OnValueChanged.SafeInvoke(this);
        }
    }
}
