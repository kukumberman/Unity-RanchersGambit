using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MayansBane.UI
{
    public sealed class MB_MainMenuInteractableButton : MonoBehaviour
    {
        [SerializeField]
        private Image _imgHighlight;

        [SerializeField]
        private Image _imgArrow;

        private void Awake()
        {
            SetActive(false);
        }

        public void OnPointerEnter(BaseEventData data)
        {
            SetActive(true);
        }

        public void OnPointerExit(BaseEventData data)
        {
            SetActive(false);
        }

        private void SetActive(bool active)
        {
            _imgHighlight.gameObject.SetActive(active);
            _imgArrow.gameObject.SetActive(active);
        }
    }
}
