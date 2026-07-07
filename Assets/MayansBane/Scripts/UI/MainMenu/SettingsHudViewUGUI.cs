using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using UnityEngine;
using UnityEngine.UI;

namespace MayansBane.UI
{
    public sealed class SettingsHudModel : Observable
    {
        public bool IsWebPlatform;
        public MB_Settings Settings;
    }

    public sealed class SettingsHudViewUGUI : BehaviourWithModel<SettingsHudModel>
    {
        private static readonly string[] s_OptionNotAvailable = new string[] { "Not available" };

        public event Action OnCloseClicked;
        public event Action OnChanged;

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

        protected override void OnEnable()
        {
            _btnClose.onClick.AddListener(OnCloseButtonClicked);

            _resolution.OnValueChanged += Resolution_OnValueChanged;
            _displayMode.OnValueChanged += DisplayMode_OnValueChanged;
            _monitor.OnValueChanged += Monitor_OnValueChanged;
            _language.OnValueChanged += Language_OnValueChanged;

            _masterVolume.OnValueChanged += MasterVolume_OnValueChanged;
            _musicVolume.OnValueChanged += MusicVolume_OnValueChanged;
            _effectVolume.OnValueChanged += EffectVolume_OnValueChanged;
        }

        protected override void OnDisable()
        {
            _btnClose.onClick.RemoveListener(OnCloseButtonClicked);

            _resolution.OnValueChanged -= Resolution_OnValueChanged;
            _displayMode.OnValueChanged -= DisplayMode_OnValueChanged;
            _monitor.OnValueChanged -= Monitor_OnValueChanged;
            _language.OnValueChanged -= Language_OnValueChanged;

            _masterVolume.OnValueChanged -= MasterVolume_OnValueChanged;
            _musicVolume.OnValueChanged -= MusicVolume_OnValueChanged;
            _effectVolume.OnValueChanged -= EffectVolume_OnValueChanged;
        }

        protected override void OnApplyModel(SettingsHudModel model)
        {
            GatherSystemValues();

            UpdateText();

            UpdateInitialValue();
        }

        protected override void OnModelChanged(SettingsHudModel model)
        {
            UpdateText();
        }

        private void OnCloseButtonClicked()
        {
            OnCloseClicked.SafeInvoke();
        }

        private void Resolution_OnValueChanged(SettingsWidgetCarousel sender)
        {
            Model.Settings.ResolutionSize = _resolutionValues[sender.Value];

            OnChanged.SafeInvoke();
        }

        private void DisplayMode_OnValueChanged(SettingsWidgetCarousel sender)
        {
            Model.Settings.ScreenMode = _displayValues[sender.Value].Mode;

            OnChanged.SafeInvoke();
        }

        private void Monitor_OnValueChanged(SettingsWidgetCarousel sender)
        {
            Model.Settings.Monitor = sender.Value;

            OnChanged.SafeInvoke();
        }

        private void Language_OnValueChanged(SettingsWidgetCarousel sender)
        {
            Model.Settings.PreferredLanguage = _languages[sender.Value];

            OnChanged.SafeInvoke();
        }

        private void MasterVolume_OnValueChanged(SettingsWidgetSlider sender)
        {
            Model.Settings.MasterVolume01 = sender.Value;

            OnChanged.SafeInvoke();
        }

        private void MusicVolume_OnValueChanged(SettingsWidgetSlider sender)
        {
            Model.Settings.MusicVolume01 = sender.Value;

            OnChanged.SafeInvoke();
        }

        private void EffectVolume_OnValueChanged(SettingsWidgetSlider sender)
        {
            Model.Settings.EffectsVolume01 = sender.Value;

            OnChanged.SafeInvoke();
        }

        private void GatherSystemValues()
        {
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

            if (!Model.IsWebPlatform)
            {
                var displays = new List<DisplayInfo>();
                Screen.GetDisplayLayout(displays);

                _monitorValues = displays
                    .Select((x, idx) => string.Format("{0}: {1}", idx, x.name))
                    .ToArray();
            }
            else
            {
                _monitorValues = s_OptionNotAvailable;
            }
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

            _language.SetItems(_languages.Select(x => x.ToString()).ToArray());

            if (Model.IsWebPlatform)
            {
                _resolution.SetItems(s_OptionNotAvailable);
                _displayMode.SetItems(s_OptionNotAvailable);
                _monitor.SetItems(s_OptionNotAvailable);

                return;
            }

            _resolution.SetItems(
                _resolutionValues.Select(vec => string.Format("{0}x{1}", vec.x, vec.y)).ToArray()
            );
            _displayMode.SetItems(_displayValues.Select(x => x.Name).ToArray());
            _monitor.SetItems(_monitorValues);
        }

        private void UpdateInitialValue()
        {
            var settings = Model.Settings;

            var currentResolution = Screen.currentResolution;
            var currentResolutionSize = new Vector2Int(
                currentResolution.width,
                currentResolution.height
            );

            var screenSizes = new Vector2Int[] { settings.ResolutionSize, currentResolutionSize, };

            var resolutionIndex = -1;

            foreach (var item in screenSizes)
            {
                resolutionIndex = Array.FindIndex(
                    _resolutionValues,
                    (vec) => vec == currentResolutionSize
                );

                if (resolutionIndex != -1)
                {
                    break;
                }
            }

            var displayModeIndex = Array.FindIndex(
                _displayValues,
                (x) => x.Mode == settings.ScreenMode
            );
            var monitorIndex = settings.Monitor;
            var languageIndex = Array.FindIndex(_languages, (x) => x == settings.PreferredLanguage);

            _resolution.SetValueWithoutNotify(resolutionIndex);
            _displayMode.SetValueWithoutNotify(displayModeIndex);
            _monitor.SetValueWithoutNotify(monitorIndex);
            _language.SetValueWithoutNotify(languageIndex);

            _masterVolume.SetValueWithoutNotify(settings.MasterVolume01);
            _musicVolume.SetValueWithoutNotify(settings.MusicVolume01);
            _effectVolume.SetValueWithoutNotify(settings.EffectsVolume01);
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
