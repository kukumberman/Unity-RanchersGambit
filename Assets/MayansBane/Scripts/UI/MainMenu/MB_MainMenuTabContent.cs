using UnityEngine;

namespace MayansBane.UI
{
    public sealed class MB_MainMenuTabContent : MonoBehaviour
    {
        [SerializeField]
        private MB_TabGroupType _type;

        public MB_TabGroupType TabType => _type;
    }
}
