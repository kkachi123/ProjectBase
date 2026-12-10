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

        [Header("화면 흔들림")]
        [SerializeField] private CameraShakeSettings _playerDamagedShake = new() { amplitude = 0.15f, duration = 0.2f };
        [SerializeField] private CameraShakeSettings _bossLandingShake = new() { amplitude = 0.3f, duration = 0.3f };

        public float HitStopDuration => _hitStopDuration;
        public float HitStopTimeScale => _hitStopTimeScale;
        public CameraShakeSettings PlayerDamagedShake => _playerDamagedShake;
        public CameraShakeSettings BossLandingShake => _bossLandingShake;
    }
}
