namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Player의 적중과 피격을 히트 스톱과 화면 흔들림으로 연결한다.</summary>
    [RequireComponent(typeof(PlayerController), typeof(AgentAttackBox2D))]
    public class PlayerHitFeedback : MonoBehaviour
    {
        [SerializeField] private HitFeedbackSettings _settings;

        private AgentAttackBox2D _attackBox;
        private PlayerController _controller;

        private void Awake()
        {
            _attackBox = GetComponent<AgentAttackBox2D>();
            _controller = GetComponent<PlayerController>();
        }

        // Health 초기화(AgentController.Awake)가 끝난 뒤 구독한다.
        private void Start()
        {
            _attackBox.HitLanded += OnHitLanded;
            _controller.Health.Damaged += OnDamaged;
        }

        private void OnDestroy()
        {
            _attackBox.HitLanded -= OnHitLanded;
            _controller.Health.Damaged -= OnDamaged;
        }

        private void OnDamaged()
        {
            Managers.Instance.HitStop.Stop(_settings.PlayerDamagedHitStopDuration, _settings.PlayerDamagedHitStopTimeScale);
            Managers.Instance.Camera.Shake(_settings.PlayerDamagedShake);
        }

        private void OnHitLanded()
        {
            Managers.Instance.HitStop.Stop(_settings.HitStopDuration, _settings.HitStopTimeScale);
            Managers.Instance.Camera.Shake(_settings.PlayerHitShake);
        }
    }
}
