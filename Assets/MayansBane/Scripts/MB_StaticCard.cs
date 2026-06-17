using UnityEngine;

namespace MayansBane
{
    public sealed class MB_StaticCard : MonoBehaviour
    {
        public static readonly int s_RedCardIndex = 0;
        public static readonly int s_GreenCardIndex = 1;

        public Sprite CellSprite;
        public Sprite IconShadowSprite;

        public Sprite[] Sprites = new Sprite[2];
        public int Points;

        [TextArea(5, 10)]
        public string Description;

        public Sprite GetPlayerSprite()
        {
            return Sprites[s_GreenCardIndex];
        }

        public Sprite GetEnemySprite()
        {
            return Sprites[s_RedCardIndex];
        }
    }
}
