using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace MayansBane.UI
{
    public sealed class SettingsHudViewUGUI : MonoBehaviour
    {
        public event Action OnCloseClicked;

        [SerializeField]
        private Button _btnClose;

        [Header("Widgets")]
        [SerializeField]
        private SettingsWidgetCarousel _resolution;

        [SerializeField]
        private SettingsWidgetCarousel _displayMode;

        [SerializeField]
        private SettingsWidgetCarousel _monitor;

        [SerializeField]
        private SettingsWidgetSlider _masterVolume;

        [SerializeField]
        private SettingsWidgetSlider _musicVolume;

        [SerializeField]
        private SettingsWidgetSlider _effectVolume;

        [SerializeField]
        private SettingsWidgetCarousel _language;

        private SystemLanguage[] _languages;
        private Vector2Int[] _resolutionValues;
        private ScreenModeData[] _displayValues;
        private string[] _monitorValues;

        private void Start()
        {
            GatherSystemValues();

            UpdateText();

            UpdateInitialValue();
        }

        private void OnEnable()
        {
            _btnClose.onClick.AddListener(OnCloseButtonClicked);

            _resolution.OnValueChanged += Resolution_OnValueChanged;
            _displayMode.OnValueChanged += DisplayMode_OnValueChanged;
            _monitor.OnValueChanged += Monitor_OnValueChanged;
        }

        private void OnDisable()
        {
            _btnClose.onClick.RemoveListener(OnCloseButtonClicked);

            _resolution.OnValueChanged -= Resolution_OnValueChanged;
            _displayMode.OnValueChanged -= DisplayMode_OnValueChanged;
            _monitor.OnValueChanged -= Monitor_OnValueChanged;
        }

        private void OnCloseButtonClicked()
        {
            OnCloseClicked.SafeInvoke();
        }

        private void Resolution_OnValueChanged(SettingsWidgetCarousel sender)
        {
            UpdateScreen();
        }

        private void DisplayMode_OnValueChanged(SettingsWidgetCarousel sender)
        {
            UpdateScreen();
        }

        private void Monitor_OnValueChanged(SettingsWidgetCarousel sender)
        {
            Display.displays[sender.Value].Activate();
        }

        private void GatherSystemValues()
        {
            var displays = new List<DisplayInfo>();
            Screen.GetDisplayLayout(displays);

            Resolution[] resolutions = Screen.resolutions;

            _resolutionValues = resolutions
                .Select(x => new Vector2Int(x.width, x.height))
                .Distinct()
                .OrderBy(vec => vec.x)
                .ToArray();

            _languages = new SystemLanguage[] { SystemLanguage.English, SystemLanguage.Ukrainian, };

            _displayValues = new ScreenModeData[]
            {
                new("Fullscreen", FullScreenMode.ExclusiveFullScreen),
                new("Borderless", FullScreenMode.FullScreenWindow),
                new("Windowed", FullScreenMode.Windowed),
            };

            _monitorValues = displays
                .Select((x, idx) => string.Format("{0}: {1}", idx, x.name))
                .ToArray();
        }

        private void UpdateText()
        {
            _resolution.SetName("Resolution");
            _displayMode.SetName("Display mode");
            _monitor.SetName("Monitor");
            _language.SetName("Language");

            _masterVolume.SetName("Overall volume");
            _musicVolume.SetName("Music volume");
            _effectVolume.SetName("Effects volume");

            _masterVolume.SetMinMax(0f, 1f);
            _musicVolume.SetMinMax(0f, 1f);
            _effectVolume.SetMinMax(0f, 1f);

            _resolution.SetItems(
                _resolutionValues.Select(vec => string.Format("{0}x{1}", vec.x, vec.y)).ToArray()
            );
            _displayMode.SetItems(_displayValues.Select(x => x.Name).ToArray());
            _monitor.SetItems(_monitorValues);
            _language.SetItems(_languages.Select(x => x.ToString()).ToArray());
        }

        private void UpdateInitialValue()
        {
            var currentResolution = Screen.currentResolution;

            var resolutionIndex = Array.FindIndex(
                _resolutionValues,
                (vec) => vec.x == currentResolution.width && vec.y == currentResolution.height
            );

            if (resolutionIndex == -1)
            {
                resolutionIndex = 0;
            }

            _resolution.SetValueWithoutNotify(resolutionIndex);
            _displayMode.SetValueWithoutNotify(0);
            _monitor.SetValueWithoutNotify(0);
            _language.SetValueWithoutNotify(0);

            _masterVolume.SetValueWithoutNotify(0);
            _musicVolume.SetValueWithoutNotify(0);
            _effectVolume.SetValueWithoutNotify(0);
        }

        private void UpdateScreen()
        {
            var vec = _resolutionValues[_resolution.Value];
            var mode = _displayValues[_displayMode.Value].Mode;
            Screen.SetResolution(vec.x, vec.y, mode, Screen.currentResolution.refreshRateRatio);
        }

        private sealed class ScreenModeData
        {
            public string Name;
            public FullScreenMode Mode;

            public ScreenModeData(string name, FullScreenMode mode)
            {
                Name = name;
                Mode = mode;
            }
        }
    }
}
