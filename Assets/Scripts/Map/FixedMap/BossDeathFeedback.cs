namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    /// <summary>처치 순간의 감속과 흔들림, 무너질 때의 파편을 담당한다.</summary>
    public sealed class BossDeathFeedback : MonoBehaviour
    {
        [SerializeField] private BossController _boss;
        [SerializeField] private HitFeedbackSettings _settings;
        [SerializeField] private ParticleSystem _debris;
        [SerializeField, Min(0f)] private float _collapseTime = 1.54f;

        /// <summary>사망 상태에 진입할 때 한 번만 연출을 시작한다.</summary>
        private void OnEnable()
        {
            if (_boss == null) return;

            Observable.FromEvent<Action<Type>, Type>(handler => handler,
                    handler => _boss.StateChanged += handler,
                    handler => _boss.StateChanged -= handler)
                .Where(state => state == typeof(DeathState))
                .Take(1)
                .TakeUntilDisable(this)
                .Subscribe(_ => Play());
        }

        /// <summary>치명타의 히트 스톱 이후 감속을 적용하고 사망 모션에 파편을 맞춘다.</summary>
        private void Play()
        {
            var managers = Managers.Instance;
            managers.HitStop.Stop(_settings.BossDeathSlowDuration, _settings.BossDeathTimeScale);
            managers.Camera.Shake(_settings.BossDeathShake);
            Observable.Timer(TimeSpan.FromSeconds(_collapseTime))
                .TakeUntilDisable(_boss)
                .TakeUntilDisable(this)
                .Subscribe(_ => Instantiate(_debris, _boss.transform.position, Quaternion.identity, transform));
        }
    }
}
