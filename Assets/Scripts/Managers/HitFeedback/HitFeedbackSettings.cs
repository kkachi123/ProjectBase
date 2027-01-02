namespace ProjectRE
{
    using UnityEngine;

    /// <summary>히트 스톱·화면 흔들림 수치.</summary>
    [CreateAssetMenu(menuName = "ProjectRE/Hit Feedback Settings")]
    public class HitFeedbackSettings : ScriptableObject
    {
        [Header("Player 적중")]
        [Tooltip("적중 시 시간을 늦추는 실제 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _hitStopDuration = 0.06f;
        [Tooltip("히트 스톱 동안의 시간 배속입니다.")]
        [SerializeField, Range(0.01f, 1f)] private float _hitStopTimeScale = 0.05f;

        [Header("Player 피격")]
        [Tooltip("맞았을 때 시간을 늦추는 실제 시간(초)입니다. 쓰러지는 피해에도 적용합니다.")]
        [SerializeField, Min(0f)] private float _playerDamagedHitStopDuration = 0.12f;
        [SerializeField, Range(0.01f, 1f)] private float _playerDamagedHitStopTimeScale = 0.05f;

        [Header("화면 흔들림")]
        [SerializeField] private CameraShakeSettings _playerHitShake = new() { amplitude = 0.2f, duration = 0.12f };
        [SerializeField] private CameraShakeSettings _playerDamagedShake = new() { amplitude = 0.35f, duration = 0.25f };
        [SerializeField] private CameraShakeSettings _bossLandingShake = new() { amplitude = 0.3f, duration = 0.3f };

        [Header("보스 그로기")]
        [SerializeField, Min(0f)] private float _bossStaggerHitStopDuration = 0.12f;
        [SerializeField, Range(0.01f, 1f)] private float _bossStaggerHitStopTimeScale = 0.05f;
        [SerializeField] private CameraShakeSettings _bossStaggerShake = new() { amplitude = 0.4f, duration = 0.25f };

        [Header("보스 페이즈 전환")]
        [SerializeField] private CameraShakeSettings _bossPhaseChangeShake = new() { amplitude = 0.5f, duration = 0.5f };

        [Header("보스 처치")]
        [SerializeField, Min(0f)] private float _bossDeathSlowDuration = 0.3f;
        [SerializeField, Range(0.01f, 1f)] private float _bossDeathTimeScale = 0.4f;
        [SerializeField] private CameraShakeSettings _bossDeathShake = new() { amplitude = 0.5f, duration = 0.3f };

        public float HitStopDuration => _hitStopDuration;
        public float HitStopTimeScale => _hitStopTimeScale;
        public float PlayerDamagedHitStopDuration => _playerDamagedHitStopDuration;
        public float PlayerDamagedHitStopTimeScale => _playerDamagedHitStopTimeScale;
        public CameraShakeSettings PlayerHitShake => _playerHitShake;
        public CameraShakeSettings PlayerDamagedShake => _playerDamagedShake;
        public CameraShakeSettings BossLandingShake => _bossLandingShake;
        public float BossStaggerHitStopDuration => _bossStaggerHitStopDuration;
        public float BossStaggerHitStopTimeScale => _bossStaggerHitStopTimeScale;
        public CameraShakeSettings BossStaggerShake => _bossStaggerShake;
        public CameraShakeSettings BossPhaseChangeShake => _bossPhaseChangeShake;
        public float BossDeathSlowDuration => _bossDeathSlowDuration;
        public float BossDeathTimeScale => _bossDeathTimeScale;
        public CameraShakeSettings BossDeathShake => _bossDeathShake;
    }
}
