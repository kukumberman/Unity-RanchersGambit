using Core;
using UnityEngine;
using Text = TMPro.TextMeshProUGUI;

namespace MayansBane
{
    public sealed class MB_PlayerTitleModel : Observable
    {
        public MB_ActorType Actor;
        public string Name;
        public int Points;
    }

    public sealed class MB_PlayerTitleView : BehaviourWithModel<MB_PlayerTitleModel>
    {
        [SerializeField]
        private Text _txtName;

        [SerializeField]
        private Text _txtPoints;

        public MB_PlayerTitleModel ModelRef => Model;

        protected override void OnModelChanged(MB_PlayerTitleModel model)
        {
            _txtName.text = model.Name;
            _txtPoints.text = string.Format("{0}", model.Points);
        }
    }
}
