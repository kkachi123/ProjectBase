namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    /// <summary>부모 Agent의 비치명 체력 감소를 감지해 Visual 색상만 잠깐 바꾼다.</summary>
    public sealed class AgentDamageFlash : MonoBehaviour
    {
        private const float FlashDuration = 0.12f;
        private static readonly Color DamageTint = new(1f, 0.48f, 0.48f);

        [Tooltip("함께 깜빡일 Renderer입니다. 컴포넌트를 붙일 때 자식 SpriteRenderer로 채웁니다.")]
        [SerializeField] private SpriteRenderer[] _renderers;

        private Health _health;
        private Color[] _originalColors;
        private IDisposable _subscription;
        private float _flashUntil;

        private void Reset() => _renderers = GetComponentsInChildren<SpriteRenderer>(true);

        private void Awake()
        {
            _health = GetComponentInParent<Health>();
            // SPUM 캐릭터처럼 부위마다 색이 다를 수 있어 Renderer별 원래 색을 기억한다.
            _originalColors = new Color[_renderers.Length];
            for (int i = 0; i < _renderers.Length; i++)
                _originalColors[i] = _renderers[i].color;
        }

        private void OnEnable()
        {
            _subscription = _health.CurrentHealth.Pairwise()
                .Where(health => health.Current < health.Previous && health.Current > 0f)
                .Subscribe(_ =>
                {
                    for (int i = 0; i < _renderers.Length; i++)
                        _renderers[i].color = _originalColors[i] * DamageTint;
                    _flashUntil = Time.time + FlashDuration;
                });
        }

        private void Update()
        {
            if (_flashUntil > 0f && Time.time >= _flashUntil)
                ResetColor();
        }

        private void OnDisable()
        {
            _subscription.Dispose();
            _subscription = null;
            // 연출 중 비활성화되어도 다음 활성화에서 원래 색으로 시작한다.
            ResetColor();
        }

        private void ResetColor()
        {
            for (int i = 0; i < _renderers.Length; i++)
                _renderers[i].color = _originalColors[i];
            _flashUntil = 0f;
        }
    }
}
