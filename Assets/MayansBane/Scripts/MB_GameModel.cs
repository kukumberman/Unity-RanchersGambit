using Game.Config;
using Game.Domain;
using Game.Managers;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine;

namespace MayansBane
{
    public sealed class MB_GameModel : GameModel
    {
        public MB_Settings Settings;

        protected override void PopulateDefaultModel(GameConfig baseConfig)
        {
            if (baseConfig is not MB_GameConfig config)
            {
                Debug.LogWarning(
                    $"[{nameof(MB_GameConfig)}] requires [{nameof(GameConfig)}] of type [{nameof(MB_GameConfig)}]"
                );

                return;
            }

            Settings = MB_Settings.Default();
        }

        public MB_Settings GetSettings()
        {
            if (Settings == null)
            {
                Settings = MB_Settings.Default();
            }

            return Settings;
        }
    }

    public sealed class MB_Settings
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public SystemLanguage PreferredLanguage;

        public Vector2Int ResolutionSize;

        [JsonConverter(typeof(StringEnumConverter))]
        public FullScreenMode ScreenMode;

        public int Monitor;
        public float MasterVolume01;
        public float MusicVolume01;
        public float EffectsVolume01;

        public static MB_Settings Default()
        {
            var resolution = Screen.currentResolution;

            return new MB_Settings
            {
                PreferredLanguage = SystemLanguage.English,
                ResolutionSize = new Vector2Int(resolution.width, resolution.height),
                ScreenMode = FullScreenMode.FullScreenWindow,
                Monitor = 0,
                MasterVolume01 = 0.5f,
                MusicVolume01 = 0.5f,
                EffectsVolume01 = 0.5f,
            };
        }
    }
}
