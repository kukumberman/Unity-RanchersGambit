using UnityEngine;
using UnityEngine.EventSystems;

namespace MayansBane.UI
{
    public sealed class MB_SettingsInteractableButton : MonoBehaviour
    {
        [SerializeField]
        private GameObject _highlight;

        private void Awake()
        {
            SetActive(false);
        }

        private void OnDisable()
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
            _highlight.SetActive(active);
        }
    }
}
