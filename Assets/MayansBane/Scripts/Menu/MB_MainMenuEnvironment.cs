using MayansBane.UI;
using PrimeTween;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MayansBane
{
    public sealed class MB_MainMenuEnvironment : MonoBehaviour
    {
        private static readonly string s_KeyTime01 = "_Time01";
        private static readonly string s_KeyTextureLight = "_TextureLight";
        private static readonly string s_KeyTextureDark = "_TextureDark";

        [SerializeField]
        private Texture2D _textureLight;

        [SerializeField]
        private Texture2D _textureDark;

        [SerializeField]
        private Material _materialDefault;

        [SerializeField]
        private Material _materialAnimation;

        [SerializeField]
        private MeshRenderer _meshRenderer;

        [SerializeField]
        private Transform[] _fireItems;

        [Header("Tween")]
        [SerializeField]
        private TweenSettings _tweenSettingsBackgroundLerp;

        [SerializeField]
        private TweenSettings _tweenSettingsPanelAlpha;

        [SerializeField]
        private TweenSettings _tweenSettingsPanelScale;

        [SerializeField]
        private TweenSettings _tweenSettingsBlackColor;

        [SerializeField]
        private TweenSettings _tweenSettingsFireScale;

        [Space]
        [Range(0f, 1f)]
        [SerializeField]
        private float _panelInitialScale01 = 0.5f;

        [Header("Buttons")]
        [SerializeField]
        private bool _animateButtons = false;

        [SerializeField]
        private float _menuButtonsStartDelay = 1f;

        [SerializeField]
        private float _menuButtonsStepDelay = 0.2f;

        private Material _dynamicMaterialDefault;
        private Material _dynamicMaterialAnimation;

        private MainMenuHudViewUGUI _hud;

        private Sequence _sequence;

        private void Awake()
        {
            Setup();
        }

        private void OnDestroy()
        {
            Cleanup();
        }

#if UNITY_EDITOR
        private void Update()
        {
            if (Keyboard.current[Key.Space].wasPressedThisFrame)
            {
                PlayAnimation();
            }
        }
#endif

        private void Setup()
        {
            _dynamicMaterialDefault = new Material(_materialDefault);
            _dynamicMaterialAnimation = new Material(_materialAnimation);

            _materialAnimation.SetTexture(s_KeyTextureLight, _textureLight);
            _materialAnimation.SetTexture(s_KeyTextureDark, _textureDark);
        }

        private void Cleanup()
        {
            Destroy(_dynamicMaterialDefault);
            Destroy(_dynamicMaterialAnimation);
        }

        public void PlayAnimation()
        {
            if (_sequence.isAlive)
            {
                _sequence.Stop();
            }

            _hud = FindFirstObjectByType<MainMenuHudViewUGUI>();

            // background

            _meshRenderer.sharedMaterial = _dynamicMaterialAnimation;

            ApplyBackgroundLerp(0f);

            var backgroundLerpTween = Tween
                .Custom(
                    new TweenSettings<float>(0f, 1f, _tweenSettingsBackgroundLerp),
                    ApplyBackgroundLerp
                )
                .OnComplete(OnBackgroundLerpComplete);

            // panel

            var menuPanel = _hud.MenuPanel.GetComponent<CanvasGroup>();

            menuPanel.alpha = 0f;

            var panelAlphaTween = Tween.Alpha(
                menuPanel,
                new TweenSettings<float>(0f, 1f, _tweenSettingsPanelAlpha)
            );

            var initialScale = Vector3.one * _panelInitialScale01;

            menuPanel.transform.localScale = initialScale;

            var panelScaleTween = Tween.Scale(
                menuPanel.transform,
                new TweenSettings<float>(1f, _tweenSettingsPanelScale)
            );

            // black

            var imgBlack = _hud.ImageBlack;
            imgBlack.color = Color.black;
            imgBlack.gameObject.SetActive(true);

            var blackColorTween = Tween
                .Color(imgBlack, new TweenSettings<Color>(Color.clear, _tweenSettingsBlackColor))
                .OnComplete(() =>
                {
                    imgBlack.gameObject.SetActive(false);
                });

            // fire

            var fireSequence = Sequence.Create();

            foreach (var fire in _fireItems)
            {
                fire.localScale = Vector3.zero;

                var fireTween = Tween.Scale(
                    fire,
                    new TweenSettings<float>(0f, 1f, _tweenSettingsFireScale)
                );

                fireSequence.Group(fireTween);
            }

            // run them simultaneously

            _sequence = Sequence
                .Create()
                .Group(backgroundLerpTween)
                .Group(panelAlphaTween)
                .Group(panelScaleTween)
                .Group(blackColorTween)
                .Group(fireSequence)
                .Group(MenuButtonsSequence());
        }

        private void ApplyBackgroundLerp(float time01)
        {
            _dynamicMaterialAnimation.SetFloat(s_KeyTime01, time01);
        }

        private void OnBackgroundLerpComplete()
        {
            _dynamicMaterialDefault.mainTexture = _textureLight;

            _meshRenderer.sharedMaterial = _dynamicMaterialDefault;
        }

        private Sequence MenuButtonsSequence()
        {
            var sequence = Sequence.Create();

            if (!_animateButtons)
            {
                return sequence;
            }

            for (int i = 0; i < _hud.Buttons.Length; i++)
            {
                var btn = _hud.Buttons[i];
                btn.SetActive(false);

                var delayDuration = _menuButtonsStartDelay + i * _menuButtonsStepDelay;

                var tween = Tween.Delay(delayDuration, () => btn.SetActive(true));

                sequence.Group(tween);
            }

            return sequence;
        }
    }
}
