namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    /// <summary>부모 Agent의 비치명 체력 감소를 감지해 Visual 색상만 잠깐 바꾼다.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class AgentDamageFlash : MonoBehaviour
    {
        private const float FlashDuration = 0.12f;
        private static readonly Color DamageTint = new(1f, 0.48f, 0.48f);

        private SpriteRenderer _sprite;
        private Health _health;
        private Color _originalColor;
        private IDisposable _subscription;
        private float _flashUntil;

        private void Awake()
        {
            _sprite = GetComponent<SpriteRenderer>();
            _health = GetComponentInParent<Health>();
            _originalColor = _sprite.color;
        }

        private void OnEnable()
        {
            _subscription = _health.CurrentHealth.Pairwise()
                .Where(health => health.Current < health.Previous && health.Current > 0f)
                .Subscribe(_ =>
                {
                    _sprite.color = _originalColor * DamageTint;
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
            _sprite.color = _originalColor;
            _flashUntil = 0f;
        }
    }
}
