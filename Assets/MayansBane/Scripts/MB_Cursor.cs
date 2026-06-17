using UnityEngine;

namespace MayansBane
{
    public sealed class MB_Cursor : MonoBehaviour
    {
        [SerializeField]
        private Texture2D _texture;

        [SerializeField]
        private Vector2 _hotspot;

        private void Start()
        {
            Cursor.SetCursor(_texture, _hotspot, CursorMode.Auto);
        }
    }
}
