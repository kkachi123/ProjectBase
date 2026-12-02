namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    internal sealed class DemonSlimeDamageFeedback
    {
        private const float FlashDuration = 0.12f;
        private static readonly Color DamageTint = new(1f, 0.48f, 0.48f);

        private readonly SpriteRenderer _sprite;
        private readonly Health _health;
        private readonly Color _originalColor;
        private IDisposable _subscription;
        private float _flashUntil;

        public DemonSlimeDamageFeedback(SpriteRenderer sprite, Health health)
        {
            _sprite = sprite;
            _health = health;
            _originalColor = sprite.color;
        }

        public void Enable()
        {
            _subscription = _health.CurrentHealth.Pairwise()
                .Where(health => health.Current < health.Previous && health.Current > 0f)
                .Subscribe(_ =>
                {
                    _sprite.color = _originalColor * DamageTint;
                    _flashUntil = Time.time + FlashDuration;
                });
        }

        public void Tick()
        {
            if (_flashUntil > 0f && Time.time >= _flashUntil)
                ResetColor();
        }

        public void Disable()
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
