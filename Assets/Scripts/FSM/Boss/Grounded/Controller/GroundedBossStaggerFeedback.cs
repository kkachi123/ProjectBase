namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    /// <summary>그로기 진입 충격과 유지 중 머리 위 표시를 관리한다.</summary>
    [RequireComponent(typeof(BossController))]
    public sealed class GroundedBossStaggerFeedback : MonoBehaviour
    {
        [SerializeField] private HitFeedbackSettings _settings;
        [SerializeField] private SoundCue _impactSound;
        [SerializeField] private ParticleSystem _impactBurst;
        [SerializeField] private ParticleSystem _staggerParticles;
        private BossController _controller;

        /// <summary>보스의 실제 상태 전환을 구독한다.</summary>
        private void OnEnable()
        {
            _controller = GetComponent<BossController>();
            Observable.FromEvent<Action<Type>, Type>(handler => handler,
                    handler => _controller.StateChanged += handler,
                    handler => _controller.StateChanged -= handler)
                .TakeUntilDisable(this)
                .Subscribe(OnStateChanged);
        }

        /// <summary>그로기 진입에 충격을 맞추고 다른 상태로 넘어갈 때 표시를 지운다.</summary>
        private void OnStateChanged(Type state)
        {
            if (state != typeof(HitState))
            {
                ClearParticles();
                return;
            }

            var managers = Managers.Instance;
            managers.HitStop.Stop(_settings.BossStaggerHitStopDuration, _settings.BossStaggerHitStopTimeScale);
            managers.Camera.Shake(_settings.BossStaggerShake);
            managers.Sound.Play(_impactSound);
            _impactBurst.Play();
            _staggerParticles.Play();
        }

        /// <summary>비활성화된 보스에 남은 입자를 제거한다.</summary>
        private void OnDisable() => ClearParticles();

        /// <summary>충격과 유지 표시를 함께 종료한다.</summary>
        private void ClearParticles()
        {
            _impactBurst.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            _staggerParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
