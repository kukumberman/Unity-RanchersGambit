using Game.Config;
using Game.Domain;
using UnityEngine;

namespace Root
{
    public sealed class RanchersGambitGameModel : GameModel
    {
        protected override void PopulateDefaultModel(GameConfig baseConfig)
        {
            if (baseConfig is not RanchersGambitGameConfig config)
            {
                Debug.LogWarning(
                    $"[{nameof(RanchersGambitGameModel)}] requires [{nameof(GameConfig)}] of type [{nameof(RanchersGambitGameConfig)}]"
                );

                return;
            }
        }
    }
}
