using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

namespace MayansBane
{
    public sealed class MB_CardFanView : MonoBehaviour
    {
        private SplineContainer _splineContainer;

        [SerializeField]
        private Transform _cardsParent;

        [SerializeField]
        private MB_CardView _cardPrefab;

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

            var item = Instantiate(_cardPrefab, _cardsParent);
            item.Model = new MB_CardViewModel
            {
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
            var position = _splineContainer.EvaluatePosition(time);
            position = _camera.WorldToScreenPoint(position);

            var tangent = _splineContainer.EvaluateTangent(time);

            var rotation = Quaternion.LookRotation(
                Vector3.forward,
                Vector3.Cross(Vector3.forward, tangent).normalized
            );

            return new MB_CardViewModel.SplineTransform
            {
                Position = position,
                Rotation = rotation
            };
        }
    }
}
