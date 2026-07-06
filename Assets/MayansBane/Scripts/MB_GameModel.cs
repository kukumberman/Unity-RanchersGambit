using Game.Config;
using Game.Domain;
using UnityEngine;

namespace MayansBane
{
    public sealed class MB_GameModel : GameModel
    {
        protected override void PopulateDefaultModel(GameConfig baseConfig)
        {
            if (baseConfig is not MB_GameConfig config)
            {
                Debug.LogWarning(
                    $"[{nameof(MB_GameConfig)}] requires [{nameof(GameConfig)}] of type [{nameof(MB_GameConfig)}]"
                );

                return;
            }
        }
    }
}
