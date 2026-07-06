using Injection;
using UnityEngine;
using UnityEngine.Splines;

namespace MayansBane
{
    public sealed class MB_ArrowView : MonoBehaviour
    {
        private SplineContainer _splineContainer;

        [SerializeField]
        private GameObject _arrowHeadPrefab;

        [SerializeField]
        private GameObject _arrowNodePrefab;

        [SerializeField]
        private int _arrowNodeCount;

        [SerializeField]
        private AnimationCurve _timeCurve;

        [SerializeField]
        private AnimationCurve _scaleCurve;

        [SerializeField]
        private Vector2[] _tangentMultipliers = new Vector2[2]
        {
            new Vector2(-0.3f, 0.8f),
            new Vector2(0.1f, 1.4f)
        };

        private Camera _camera;

        private Transform _parent;

        private void Awake()
        {
            _camera = Camera.main;

            _parent = transform;

            _parent.DestroyChildrens();

            for (int i = 0; i < _arrowNodeCount; i++)
            {
                Instantiate(_arrowNodePrefab, _parent);
            }

            Instantiate(_arrowHeadPrefab, _parent);
        }

        private void Start()
        {
            _splineContainer = Context.Current.Get<MB_GameView>().SplineArrow;
        }

        public void HandleUpdate(Vector2 from, Vector2 to)
        {
            var fromWS = _camera.ScreenToWorldPoint(from);
            var toWS = _camera.ScreenToWorldPoint(to);

            fromWS.z = 0;
            toWS.z = 0;

            Vector2 p0 = fromWS;
            Vector2 p3 = toWS;

            var dir = p3 - p0;

            var p1 = p0 + dir * _tangentMultipliers[0];
            var p2 = p0 + dir * _tangentMultipliers[1];

            _splineContainer.Spline.SetKnot(
                0,
                new BezierKnot { Position = fromWS, TangentOut = (Vector3)p1 - fromWS }
            );
            _splineContainer.Spline.SetKnot(
                1,
                new BezierKnot { Position = toWS, TangentIn = (Vector3)p2 - toWS }
            );

            _splineContainer.Spline.SetTangentMode(0, TangentMode.Broken);
            _splineContainer.Spline.SetTangentMode(1, TangentMode.Broken);

            var epsilon = 0.01f;
            var min = epsilon;
            var max = 1f - epsilon;

            for (int i = 0, length = _parent.childCount; i < length; i++)
            {
                var child = _parent.GetChild(i);

                var time = (float)i / (length - 1);
                time = _timeCurve.Evaluate(time);
                time = Mathf.Lerp(min, max, time);

                var scaleMultiplier = _scaleCurve.Evaluate(time);

                var position = _splineContainer.EvaluatePosition(time);
                position = _camera.WorldToScreenPoint(position);

                var tangent = _splineContainer.EvaluateTangent(time);
                var rotation = Quaternion.LookRotation(Vector3.forward, tangent);

                var scale = Vector3.one * scaleMultiplier;

                child.transform.position = position;
                child.transform.rotation = rotation;
                child.transform.localScale = scale;
            }
        }
    }
}
