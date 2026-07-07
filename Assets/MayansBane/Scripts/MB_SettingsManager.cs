using Injection;
using UnityEngine;

namespace MayansBane
{
    public sealed class MB_SettingsManager
    {
        [Inject]
        private MB_GameModel _gameModel;

        [Inject]
        private MB_AudioManager _audioManager;

        public void Apply()
        {
            if (!IsWebPlatform())
            {
                ApplyScreen();
            }

            ApplyAudio();
        }

        public bool IsWebPlatform()
        {
#if UNITY_WEBGL
            return true;
#else
            return false;
#endif
        }

        private void ApplyScreen()
        {
            var settings = _gameModel.Settings;

            var vec = settings.ResolutionSize;
            var mode = settings.ScreenMode;

            var resolution = Screen.currentResolution;
            var currentSize = new Vector2Int(resolution.width, resolution.height);

            if (currentSize != vec || mode != Screen.fullScreenMode)
            {
                Screen.SetResolution(vec.x, vec.y, mode, Screen.currentResolution.refreshRateRatio);
            }

            var display = Display.displays[settings.Monitor];

            if (!display.active)
            {
                display.Activate();
            }
        }

        private void ApplyAudio()
        {
            var settings = _gameModel.Settings;

            _audioManager.SetMasterVolume(settings.MasterVolume01);
            _audioManager.SetMusicVolume(settings.MusicVolume01);
            _audioManager.SetSfxVolume(settings.EffectsVolume01);
        }
    }
}
