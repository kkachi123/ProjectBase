namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>Player의 피격·적중·벽 점프를 이펙트로 연결한다. 이펙트는 재생이 끝나면 스스로 제거되어야 한다.</summary>
    [RequireComponent(typeof(PlayerController), typeof(Health), typeof(AgentAttackBox2D))]
    public sealed class PlayerEffectEmitter : MonoBehaviour
    {
        private static readonly Quaternion HitLeft = Quaternion.Euler(0f, 0f, 180f);
        private static readonly Quaternion Mirrored = Quaternion.Euler(0f, 180f, 0f);

        [Tooltip("이펙트의 위치를 정하는 몸통입니다.")]
        [SerializeField] private Collider2D _body;
        [Tooltip("맞으면 몸 가운데에 띄웁니다.")]
        [SerializeField] private ParticleSystem _damaged;
        [Tooltip("맞힌 대상마다 맞은 자리에 때린 방향으로 띄웁니다.")]
        [SerializeField] private ParticleSystem _hitImpact;

        [Header("벽 점프 먼지")]
        [Tooltip("벽을 찰 때 발 옆의 벽에 띄웁니다. 그림은 왼쪽 벽을 기준으로 그립니다.")]
        [SerializeField] private ParticleSystem _wallJumpDust;
        [Tooltip("탈 수 있는 벽의 레이어를 읽습니다.")]
        [SerializeField] private PlayerMotorData _motorData;
        [Tooltip("발바닥에서 먼지의 가운데까지의 높이입니다.")]
        [SerializeField, Min(0f)] private float _dustHeight = 0.19f;
        [Tooltip("몸통 옆으로 벽을 찾는 거리입니다. 벽에서 떨어진 직후의 벽 점프에서도 벽에 닿아야 합니다.")]
        [SerializeField, Min(0f)] private float _wallReach = 1f;

        private readonly RaycastHit2D[] _wallHit = new RaycastHit2D[1];
        private PlayerController _controller;
        private Health _health;
        private AgentAttackBox2D _attackBox;
        private ContactFilter2D _wallFilter;

        private bool IsFacingLeft => transform.localScale.x < 0f;

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _health = GetComponent<Health>();
            _attackBox = GetComponent<AgentAttackBox2D>();
            _wallFilter.SetLayerMask(_motorData.climbableLayers);
            _wallFilter.useTriggers = false;
        }

        private void OnEnable()
        {
            _health.Damaged += OnDamaged;
            _attackBox.TargetHit += OnTargetHit;
            _controller.StateChanged += OnStateChanged;
        }

        private void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            _attackBox.TargetHit -= OnTargetHit;
            _controller.StateChanged -= OnStateChanged;
        }

        private void OnDamaged() => Instantiate(_damaged, _body.bounds.center, Quaternion.identity);

        private void OnTargetHit(Vector2 position) =>
            Instantiate(_hitImpact, position, IsFacingLeft ? HitLeft : Quaternion.identity);

        private void OnStateChanged(Type stateType)
        {
            if (stateType == typeof(WallJumpState)) ShowWallJumpDust();
        }

        /// <summary>벽 점프에 들어가면 이미 벽 반대쪽을 보고 있으므로, 등 뒤에서 벽을 찾는다. 발 옆에 벽이 없으면 띄우지 않는다.</summary>
        private void ShowWallJumpDust()
        {
            Bounds bounds = _body.bounds;
            var foot = new Vector2(bounds.center.x, bounds.min.y + _dustHeight);
            Vector2 toWall = IsFacingLeft ? Vector2.right : Vector2.left;
            if (Physics2D.Raycast(foot, toWall, _wallFilter, _wallHit, bounds.extents.x + _wallReach) == 0) return;

            Instantiate(_wallJumpDust, _wallHit[0].point, IsFacingLeft ? Mirrored : Quaternion.identity);
        }
    }
}
