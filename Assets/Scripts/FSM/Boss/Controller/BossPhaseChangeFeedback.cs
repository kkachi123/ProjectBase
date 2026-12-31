namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    /// <summary>페이즈 전환 모션에서 힘이 터지는 순간의 소리와 화면 흔들림을 맡는다.</summary>
    [RequireComponent(typeof(BossController))]
    public sealed class BossPhaseChangeFeedback : MonoBehaviour
    {
        [SerializeField] private HitFeedbackSettings _settings;
        [SerializeField] private SoundCue _burstSound;
        [SerializeField, Min(0f), Tooltip("전환을 시작한 뒤 힘이 터질 때까지의 시간(초)입니다.")]
        private float _burstTime;

        private BossController _controller;

        private void Awake() => _controller = GetComponent<BossController>();

        private void OnEnable()
        {
            Observable.FromEvent<Action<Type>, Type>(handler => handler,
                    handler => _controller.StateChanged += handler,
                    handler => _controller.StateChanged -= handler)
                .Where(state => state == typeof(BossPhaseChangeState))
                .SelectMany(_ => Observable.Timer(TimeSpan.FromSeconds(_burstTime)))
                .TakeUntilDisable(this)
                .Subscribe(_ => Burst());
        }

        private void Burst()
        {
            Managers.Instance.Camera.Shake(_settings.BossPhaseChangeShake);
            Managers.Instance.Sound.Play(_burstSound);
        }
    }
}
