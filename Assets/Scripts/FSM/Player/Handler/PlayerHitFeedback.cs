namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    /// <summary>Player 적중을 히트 스톱으로, 피격을 화면 흔들림으로 연결한다.</summary>
    [RequireComponent(typeof(PlayerController), typeof(AgentMeleeHitHandler2D))]
    public class PlayerHitFeedback : MonoBehaviour
    {
        [SerializeField] private HitFeedbackSettings _settings;

        private AgentMeleeHitHandler2D _hitHandler;
        private IDisposable _damagedSubscription;

        private void Awake()
        {
            _hitHandler = GetComponent<AgentMeleeHitHandler2D>();
        }

        // Health 초기화(AgentController.Awake)가 끝난 뒤 구독한다.
        private void Start()
        {
            // Managers 없이 실행한 Scene(InGame 등)에는 히트 스톱·카메라 관리자가 없다.
            if (Managers.Instance == null) return;

            _hitHandler.HitLanded += OnHitLanded;
            _damagedSubscription = GetComponent<PlayerController>().Health.CurrentHealth.Pairwise()
                .Where(change => change.Current < change.Previous && change.Current > 0f)
                .Subscribe(_ => Managers.Instance.Camera.Shake(_settings.PlayerDamagedShake));
        }

        private void OnDestroy()
        {
            if (_damagedSubscription == null) return;

            _hitHandler.HitLanded -= OnHitLanded;
            _damagedSubscription.Dispose();
        }

        private void OnHitLanded() =>
            Managers.Instance.HitStop.Stop(_settings.HitStopDuration, _settings.HitStopTimeScale);
    }
}
