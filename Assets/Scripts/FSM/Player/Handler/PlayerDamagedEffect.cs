namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Player가 맞으면 몸 가운데에 피격 효과를 띄운다.</summary>
    [RequireComponent(typeof(Health))]
    public sealed class PlayerDamagedEffect : MonoBehaviour
    {
        [Tooltip("맞을 때마다 하나씩 생성합니다. 재생이 끝나면 스스로 제거되어야 합니다.")]
        [SerializeField] private ParticleSystem _burst;
        [Tooltip("효과를 띄울 몸통입니다. 이 Collider의 가운데에 생깁니다.")]
        [SerializeField] private Collider2D _body;

        private Health _health;

        private void Awake() => _health = GetComponent<Health>();

        private void OnEnable() => _health.Damaged += Show;

        private void OnDisable() => _health.Damaged -= Show;

        private void Show() => Instantiate(_burst, _body.bounds.center, Quaternion.identity);
    }
}
