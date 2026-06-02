using UnityEngine;

namespace MayansBane
{
    public sealed class MB_StaticCard : MonoBehaviour
    {
        public Sprite CellSprite;
        public Sprite[] Sprites = new Sprite[2];
        public int Points;

        [TextArea(5, 10)]
        public string Description;
    }
}
