namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Player가 맞힌 위치에 적중 효과를 때린 방향으로 띄운다.</summary>
    [RequireComponent(typeof(AgentMeleeHitHandler2D))]
    public sealed class PlayerHitImpact : MonoBehaviour
    {
        private static readonly Quaternion FacingLeft = Quaternion.Euler(0f, 0f, 180f);

        [Tooltip("맞은 대상마다 하나씩 생성합니다. 재생이 끝나면 스스로 제거되어야 합니다.")]
        [SerializeField] private ParticleSystem _impact;

        private AgentMeleeHitHandler2D _hitHandler;

        private void Awake() => _hitHandler = GetComponent<AgentMeleeHitHandler2D>();

        private void OnEnable() => _hitHandler.TargetHit += Show;

        private void OnDisable() => _hitHandler.TargetHit -= Show;

        private void Show(Vector2 position) =>
            Instantiate(_impact, position, transform.localScale.x < 0f ? FacingLeft : Quaternion.identity);
    }
}
