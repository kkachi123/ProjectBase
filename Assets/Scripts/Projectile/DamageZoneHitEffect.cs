namespace ProjectRE
{
    using UnityEngine;

    /// <summary>판정 영역에 맞은 대상의 몸에 이펙트를 붙인다.</summary>
    [RequireComponent(typeof(DamageZone2D))]
    public sealed class DamageZoneHitEffect : MonoBehaviour
    {
        [SerializeField, Tooltip("맞은 대상을 따라다니는 이펙트입니다. 재생이 끝나면 스스로 제거되어야 합니다.")]
        private ParticleSystem _particles;

        private DamageZone2D _zone;

        private void Awake() => _zone = GetComponent<DamageZone2D>();

        private void OnEnable() => _zone.TargetHit += Attach;

        private void OnDisable() => _zone.TargetHit -= Attach;

        private void Attach(Transform target)
            => Instantiate(_particles, target.position, Quaternion.identity, target);
    }
}
