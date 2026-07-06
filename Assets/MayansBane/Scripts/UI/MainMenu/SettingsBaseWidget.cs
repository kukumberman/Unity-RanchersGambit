using UnityEngine;
using Text = TMPro.TextMeshProUGUI;

namespace MayansBane.UI
{
    public abstract class SettingsBaseWidget : MonoBehaviour
    {
        [SerializeField]
        private Text _txtName;

        public void SetName(string value)
        {
            _txtName.text = value;
        }
    }
}
