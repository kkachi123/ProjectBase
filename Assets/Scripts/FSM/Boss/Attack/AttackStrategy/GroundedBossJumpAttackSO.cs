namespace ProjectRE
{
    using UnityEngine;

    /// <summary>도약 시 고정한 X 목표까지 이동하고 실제 바닥 접촉에서 착지 타격을 적용한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Jump Attack")]
    public sealed class GroundedBossJumpAttackSO : GroundedBossBoxAttackSO
    {
        [Header("점프 공격")]
        [SerializeField, Tooltip("도약을 실행하는 Animation Event의 정수 인자입니다.")]
        private int _launchCue = 2;
        [SerializeField, Tooltip("착지 모션을 완료하는 Animation Event의 정수 인자입니다.")]
        private int _completeCue = 11;
        [Tooltip("도약 시 위로 가하는 충격량입니다. 예상 체공 시간 계산에도 사용합니다.")]
        [SerializeField, Min(0f)] private float _jumpImpulse = 4f;
        [Tooltip("도약 후 이 시간(초) 안에 착지를 감지하지 못하면 피해 없이 공격을 끝냅니다.")]
        [SerializeField, Min(0f)] private float _landingTimeout = 1.2f;
        [Tooltip("점프 공격 중 착지 타격을 일으키는 바닥과 수평 이동을 막는 벽의 레이어입니다.")]
        [SerializeField] private LayerMask _terrainLayers;

        private readonly RaycastHit2D[] _terrainHits = new RaycastHit2D[8];
        private readonly ContactPoint2D[] _terrainContacts = new ContactPoint2D[8];
        private GroundedBossAttackContext _context;
        private ContactFilter2D _terrainFilter;
        private float _goalX;
        private float _direction;
        private float _horizontalSpeed;
        private float _elapsed;
        private bool _launched;
        private bool _landed;
        private bool _leftGround;
        private bool _wallBlocked;

        private protected override void InitializeGrounded(GroundedBossAttackContext context) => _context = context;

        protected override void OnPrepare()
        {
            _terrainFilter = new ContactFilter2D { useLayerMask = true, layerMask = _terrainLayers };
            _elapsed = 0f;
            _launched = false;
            _landed = false;
            _leftGround = false;
            _wallBlocked = false;
        }

        public override void OnFrame(int cue)
        {
            if (cue == _completeCue && _landed)
            {
                Finish(false);
                return;
            }

            if (cue != _launchCue || _launched || IsComplete)
                return;

            Rigidbody2D body = _context.Body.attachedRigidbody;
            // 준비 모션이 끝나는 도약 Cue 시점의 Player 위치로 목표를 고정한다.
            _goalX = _context.Encounter.ClampX(_context.Encounter.PlayerPosition.x);
            float deltaX = _goalX - body.position.x;
            _direction = Mathf.Sign(deltaX == 0f ? _context.Owner.localScale.x : deltaX);
            _horizontalSpeed = Mathf.Abs(deltaX) / GetTravelTime(body);
            _launched = true;
            Motor.Jump(_jumpImpulse);
            _context.SetJumpAirborne?.Invoke(true);
        }

        private float GetTravelTime(Rigidbody2D body)
        {
            float gravity = -Physics2D.gravity.y * body.gravityScale;
            float launchSpeed = _jumpImpulse / body.mass;
            float flightTime = gravity > 0f ? 2f * launchSpeed / gravity : _landingTimeout;
            // 출발 높이로 돌아오는 물리 스텝 전에 수평 이동을 마친다.
            return Mathf.Max(Time.fixedDeltaTime, flightTime - Time.fixedDeltaTime);
        }

        /// <summary>실제 접지 이탈과 하강 후 착지를 기준으로 타격.</summary>
        public override void FixedExecute(float deltaTime)
        {
            if (!_launched || _landed || IsComplete)
                return;

            _elapsed += deltaTime;
            _leftGround |= !_context.Ground.IsGrounded;
            if (_leftGround && Motor.VerticalVelocity <= 0f && HasFloorContact())
            {
                _landed = true;
                Motor.StopHorizontal();
                ApplyHit();
                _context.SetJumpAirborne?.Invoke(false);
                _context.OnJumpLanded?.Invoke();
                return;
            }

            if (_elapsed >= _landingTimeout)
            {
                Finish(false);
                return;
            }

            MoveTowardsGoal(deltaTime);
        }

        public override void End()
        {
            base.End();
            _context.SetJumpAirborne?.Invoke(false);
        }

        private bool HasFloorContact()
        {
            int count = _context.Body.GetContacts(_terrainFilter, _terrainContacts);
            for (int i = 0; i < count; i++)
                if (_terrainContacts[i].normal.y > 0.5f)
                    return true;

            return false;
        }

        private void MoveTowardsGoal(float deltaTime)
        {
            Vector2 forward = Vector2.right * _direction;
            float currentX = _context.Body.attachedRigidbody.position.x;
            float remaining = Mathf.Max(0f, (_goalX - currentX) * _direction);
            float stepDistance = Mathf.Min(remaining, _horizontalSpeed * deltaTime);
            if (!_wallBlocked && stepDistance > 0f)
                _wallBlocked = HasWallAhead(forward, stepDistance);

            float speed = _wallBlocked ? 0f : stepDistance / deltaTime;
            Motor.Move(forward, speed);
        }

        /// <summary>몸통 경로에서 진행 방향에 맞서는 벽면 확인.</summary>
        private bool HasWallAhead(Vector2 forward, float distance)
        {
            int count = _context.Body.Cast(forward, _terrainFilter, _terrainHits, distance);
            for (int i = 0; i < count; i++)
            {
                if (Vector2.Dot(_terrainHits[i].normal, forward) < -0.5f)
                    return true;
            }

            return false;
        }
    }
}
