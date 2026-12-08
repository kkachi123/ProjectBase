namespace ProjectRE
{
    using UnityEngine;

    /// <summary>도약 시 고정한 X 목표까지 이동하고 실제 바닥 접촉에서 착지 타격을 적용한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Jump Attack")]
    public sealed class GroundedBossJumpAttackSO : GroundedBossBoxAttackSO
    {
        [Header("점프 공격")]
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

        /// <summary>도약과 착지 판정에 필요한 전투 참조를 보관한다.</summary>
        private protected override void InitializeGrounded(GroundedBossAttackContext context) => _context = context;

        /// <summary>공격 시작 시 지형 필터를 만들고 점프 상태를 초기화한다.</summary>
        protected override void OnPrepare()
        {
            _terrainFilter = new ContactFilter2D { useLayerMask = true, layerMask = _terrainLayers };
            _elapsed = 0f;
            _launched = false;
            _landed = false;
            _leftGround = false;
            _wallBlocked = false;
        }

        /// <summary>실제 착지 후 착지 모션의 종료 이벤트에서 공격을 완료한다.</summary>
        public override void OnAnimationEnd()
        {
            if (_landed)
                TryComplete();
        }

        /// <summary>도약 이벤트에서 Player의 X를 목표로 고정하고 점프한다.</summary>
        public override void OnFrame(int parameter)
        {
            if (_launched || IsComplete)
                return;

            Rigidbody2D body = _context.Body.attachedRigidbody;
            _goalX = _context.Encounter.ClampX(_context.Encounter.PlayerPosition.x);
            float deltaX = _goalX - body.position.x;
            _direction = Mathf.Sign(deltaX == 0f ? _context.Owner.localScale.x : deltaX);
            _horizontalSpeed = Mathf.Abs(deltaX) / GetTravelTime(body);
            _launched = true;
            Motor.Jump(_jumpImpulse);
            _context.SetJumpAirborne?.Invoke(true);
        }

        /// <summary>착지 전에 목표 X에 도달하도록 예상 체공 시간에서 물리 스텝 한 번을 뺀다.</summary>
        private float GetTravelTime(Rigidbody2D body)
        {
            float gravity = -Physics2D.gravity.y * body.gravityScale;
            float launchSpeed = _jumpImpulse / body.mass;
            float flightTime = gravity > 0f ? 2f * launchSpeed / gravity : _landingTimeout;
            return Mathf.Max(Time.fixedDeltaTime, flightTime - Time.fixedDeltaTime);
        }

        /// <summary>도약 후 수평 이동과 착지를 처리하고, 시간 초과 시 타격 없이 완료한다.</summary>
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
                return;
            }

            if (_elapsed >= _landingTimeout)
            {
                Motor.StopHorizontal();
                TryComplete();
                return;
            }

            MoveTowardsGoal(deltaTime);
        }

        /// <summary>공격 종료 또는 중단 시 공통 정리를 실행하고 공중 모션을 해제한다.</summary>
        public override void End()
        {
            base.End();
            _context.SetJumpAirborne?.Invoke(false);
        }

        /// <summary>몸통의 지형 접촉 중 위쪽을 향하는 접촉면을 바닥으로 판정한다.</summary>
        private bool HasFloorContact()
        {
            int count = _context.Body.GetContacts(_terrainFilter, _terrainContacts);
            for (int i = 0; i < count; i++)
                if (_terrainContacts[i].normal.y > 0.5f)
                    return true;

            return false;
        }

        /// <summary>목표 X를 넘지 않도록 이동하고 벽이 감지되면 수평 이동을 멈춘다.</summary>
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

        /// <summary>이번 물리 스텝의 몸통 이동을 검사해 진행 방향을 막는 벽을 찾는다.</summary>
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
