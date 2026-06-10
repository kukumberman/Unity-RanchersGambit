using Core;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

namespace MayansBane
{
    public sealed class MB_CardSelectionModel : Observable
    {
        public bool IsVisible;
        public Sprite Sprite;
        public Color NameTextColor;
        public string Name;
        public string Description;
        public int Points;
    }

    public sealed class MB_CardSelectionView : BehaviourWithModel<MB_CardSelectionModel>
    {
        [SerializeField]
        private Image _img;

        [SerializeField]
        private Text _txtName;

        [SerializeField]
        private Text _txtDescription;

        [SerializeField]
        private Text _txtPoints;

        [SerializeField]
        private GameObject[] _active;

        protected override void OnModelChanged(MB_CardSelectionModel model)
        {
            _img.sprite = model.Sprite;
            _txtName.text = model.Name;
            _txtName.color = model.NameTextColor;
            _txtDescription.text = model.Description;
            _txtPoints.text = string.Format("{0}", model.Points);

            for (int i = 0; i < _active.Length; i++)
            {
                _active[i].SetActive(model.IsVisible);
            }
        }
    }
}
