namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class DemonSlimeDamageFeedback : MonoBehaviour
    {
        private const float FlashDuration = 0.12f;
        private static readonly Color DamageTint = new(1f, 0.48f, 0.48f);

        private SpriteRenderer _sprite;
        private Health _health;
        private Color _originalColor;
        private IDisposable _subscription;
        private float _flashUntil;

        internal void Initialize(Health health)
        {
            _sprite = GetComponent<SpriteRenderer>();
            _health = health;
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
            ResetColor();
        }

        private void ResetColor()
        {
            _sprite.color = _originalColor;
            _flashUntil = 0f;
        }
    }
}
