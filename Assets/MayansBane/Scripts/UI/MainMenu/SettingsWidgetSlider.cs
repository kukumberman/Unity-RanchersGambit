using System;
using UnityEngine;
using UnityEngine.UI;

namespace MayansBane.UI
{
    public sealed class SettingsWidgetSlider : SettingsBaseWidget
    {
        public event Action<SettingsWidgetSlider> OnValueChanged;

        [SerializeField]
        private Slider _slider;

        public float Value => _slider.value;

        private void OnEnable()
        {
            _slider.onValueChanged.AddListener(SliderOnValueChanged);
        }

        private void OnDisable()
        {
            _slider.onValueChanged.RemoveListener(SliderOnValueChanged);
        }

        public void SetMinMax(float min, float max)
        {
            _slider.maxValue = max;
            _slider.minValue = min;
        }

        public void SetValueWithoutNotify(float value)
        {
            _slider.SetValueWithoutNotify(value);
        }

        private void SliderOnValueChanged(float value)
        {
            OnValueChanged.SafeInvoke(this);
        }
    }
}
