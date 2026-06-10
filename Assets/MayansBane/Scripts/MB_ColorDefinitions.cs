using System;
using UnityEngine;

namespace MayansBane
{
    public sealed class MB_ColorDefinitions : MonoBehaviour
    {
        public PlayerData Player;
        public PlayerData Enemy;

        [Serializable]
        public class PlayerData
        {
            public string Name;
            public Color Color;
        }
    }
}
