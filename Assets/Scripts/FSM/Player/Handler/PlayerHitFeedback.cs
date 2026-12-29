namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Player 적중을 히트 스톱과 화면 흔들림으로, 피격을 화면 흔들림으로 연결한다.</summary>
    [RequireComponent(typeof(PlayerController), typeof(AgentMeleeHitHandler2D))]
    public class PlayerHitFeedback : MonoBehaviour
    {
        [SerializeField] private HitFeedbackSettings _settings;

        private AgentMeleeHitHandler2D _hitHandler;
        private PlayerController _controller;

        private void Awake()
        {
            _hitHandler = GetComponent<AgentMeleeHitHandler2D>();
            _controller = GetComponent<PlayerController>();
        }

        // Health 초기화(AgentController.Awake)가 끝난 뒤 구독한다.
        private void Start()
        {
            _hitHandler.HitLanded += OnHitLanded;
            _controller.Health.Damaged += OnDamaged;
        }

        private void OnDestroy()
        {
            _hitHandler.HitLanded -= OnHitLanded;
            _controller.Health.Damaged -= OnDamaged;
        }

        // 쓰러지는 피해에서는 흔들지 않는다.
        private void OnDamaged()
        {
            if (_controller.Health.CurrentHealth.Value > 0f)
                Managers.Instance.Camera.Shake(_settings.PlayerDamagedShake);
        }

        private void OnHitLanded()
        {
            Managers.Instance.HitStop.Stop(_settings.HitStopDuration, _settings.HitStopTimeScale);
            Managers.Instance.Camera.Shake(_settings.PlayerHitShake);
        }
    }
}
