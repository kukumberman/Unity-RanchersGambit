using System.Collections.Generic;
using Core;
using UnityEngine;
using UnityEngine.Splines;
using Text = TMPro.TextMeshProUGUI;

namespace MayansBane
{
    public sealed class CardFanModel : Observable
    {
        public MB_ActorType Actor;
        public int RemainingCardAmount;
    }

    public sealed class MB_CardFanView : BehaviourWithModel<CardFanModel>
    {
        private SplineContainer _splineContainer;

        [SerializeField]
        private Transform _cardsParent;

        [SerializeField]
        private MB_CardView _cardPrefab;

        [SerializeField]
        private Transform _spawnPoint;

        [SerializeField]
        private Text _txtRemainingAmount;

        [SerializeField]
        private int _maxHandSize;

        [SerializeField]
        private float _cardHoverSpacingOffset;

        [SerializeField]
        private AnimationCurve _curve;

        [SerializeField]
        private bool _expandHorizontalWhenHover;

        private Camera _camera;
        private MB_ColorDefinitions _colorDefs;
        private List<MB_CardView> _cards = new();

        public List<MB_CardView> Cards => _cards;

        public MB_CardView CurrentItem { get; set; }

        public CardFanModel ModelRef => Model;

        protected override void OnModelChanged(CardFanModel model)
        {
            _txtRemainingAmount.text = string.Format("{0}", model.RemainingCardAmount);
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (_splineContainer == null)
            {
                return;
            }

            var resolution = 10;

            Vector3 previous = EvaluatePosition(0f);

            for (int i = 1; i <= resolution; i++)
            {
                float t = i / (float)resolution;

                Vector3 current = EvaluatePosition(t);

                Gizmos.DrawLine(previous, current);

                previous = current;
            }
        }
#endif

        public void Init(SplineContainer spline)
        {
            _splineContainer = spline;
        }

        public void AddStarterCards(IList<MB_DynamicCard> cards)
        {
            _camera = Camera.main;

            _colorDefs = FindFirstObjectByType<MB_ColorDefinitions>();

            _cardsParent.DestroyChildrens();

            foreach (var card in cards)
            {
                AddCard(card);
            }
        }

        public void AddCard(MB_DynamicCard card)
        {
            var staticCard = card.StaticCard;
            var staticCard_v2 = staticCard.GetComponent<MB_StaticCard>();

            var item = Instantiate(
                _cardPrefab,
                _spawnPoint.position,
                _spawnPoint.rotation,
                _cardsParent
            );

            item.Model = new MB_CardViewModel
            {
                Actor = Model.Actor,
                Index = _cards.Count,
                Sprite = staticCard_v2.GetPlayerSprite(),
                Name = staticCard.Name,
                NameTextColor = _colorDefs.Player.Color,
                DynamicCard = card,
            };

            _cards.Add(item);
        }

        public void UpdateCardIndices()
        {
            for (int i = 0; i < _cards.Count; i++)
            {
                var card = _cards[i];
                card.ModelRef.Index = i;
            }
        }

        public void UpdateCards()
        {
            var childCount = _cards.Count;
            var cardSpacing = 1f / _maxHandSize;
            var firstCardPosition = 0.5f - (childCount - 1) * cardSpacing * 0.5f;

            var hoverIndex = CurrentItem != null ? CurrentItem.ModelRef.Index : -1;

            var isHovering = hoverIndex != -1;

            var epsilon = 0.1f;

            if (isHovering && _expandHorizontalWhenHover)
            {
                epsilon = 0.01f;
            }

            var min = epsilon;
            var max = 1f - epsilon;

            for (int i = 0; i < childCount; i++)
            {
                var time = firstCardPosition + i * cardSpacing;

                if (childCount > _maxHandSize)
                {
                    time = (float)i / (childCount - 1);
                }

                if (isHovering)
                {
                    if (hoverIndex != i)
                    {
                        var diff = Mathf.Abs(hoverIndex - i);
                        var diff01 = (float)diff / _cards.Count;

                        var offsetMultiplier = _curve.Evaluate(diff01);

                        var offset = _cardHoverSpacingOffset * offsetMultiplier;

                        if (i > hoverIndex)
                        {
                            time += offset;
                        }
                        else
                        {
                            time -= offset;
                        }
                    }
                }

                time = Mathf.Lerp(min, max, time);

                var card = _cards[i];

                card.ModelRef.Spline = EvaluateSpline(time);

                card.MoveOnSpline();
            }
        }

        private MB_CardViewModel.SplineTransform EvaluateSpline(float time)
        {
            var position = EvaluatePosition(time);

            var tangent = _splineContainer.EvaluateTangent(time);

            var dir = Model.Actor == MB_ActorType.Player ? Vector3.forward : Vector3.back;

            var rotation = Quaternion.LookRotation(
                Vector3.forward,
                Vector3.Cross(dir, tangent).normalized
            );

            return new MB_CardViewModel.SplineTransform
            {
                Position = position,
                Rotation = rotation
            };
        }

        private Vector3 EvaluatePosition(float time)
        {
            var position = _splineContainer.EvaluatePosition(time);
            position = _camera.WorldToScreenPoint(position);
            return position;
        }
    }
}
