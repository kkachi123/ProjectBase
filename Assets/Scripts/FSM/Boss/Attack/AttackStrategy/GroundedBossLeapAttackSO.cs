namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지상 보스의 물리 도약과 착지·중단 처리.</summary>
    public abstract class GroundedBossLeapAttackSO : GroundedBossBoxAttackSO
    {
        private enum JumpPhase
        {
            Ready,
            Airborne,
            Waiting,
            Landed
        }

        private const float WallFacingDot = -0.5f;

        [Header("점프 공격")]
        [Tooltip("도약 시 위로 가하는 충격량입니다. 예상 체공 시간 계산에도 사용합니다.")]
        [SerializeField, Min(0f)] private float _jumpImpulse = 4f;
        [Tooltip("도약 후 이 시간(초) 안에 착지를 감지하지 못하면 피해 없이 공격을 끝냅니다.")]
        [SerializeField, Min(0f)] private float _landingTimeout = 1.2f;
        [Tooltip("점프 공격 중 착지 타격을 일으키는 바닥과 수평 이동을 막는 벽의 레이어입니다.")]
        [SerializeField] private LayerMask _terrainLayers;
        [Tooltip("착지 모션에서 일어서며 나아가는 거리입니다. 착지 Clip의 OnFrame 이벤트에서 옮깁니다.")]
        [SerializeField, Min(0f)] private float _landingAdvance;
        [Tooltip("착지 타격 때의 화면 흔들림 수치입니다.")]
        [SerializeField] private HitFeedbackSettings _hitFeedback;

        private GroundedBossAttackContext _context;
        private BodyTerrainProbe2D _terrain;
        private JumpPhase _phase;
        private float _goalX;
        private float _wait;
        protected float JumpImpulse => _jumpImpulse;
        protected float LandingAdvance => _landingAdvance;
        // 피해 없이 자리만 옮기는 도약인지 나타낸다.
        protected virtual bool IsTravelLeap => false;
        private float _direction;
        private float _horizontalSpeed;
        private float _elapsed;
        private bool _leftGround;

        /// <summary>도약과 착지 판정에 필요한 전투 참조와 몸통 지형 검사를 준비한다.</summary>
        private protected override void InitializeGrounded(GroundedBossAttackContext context)
        {
            _context = context;
            _terrain = new BodyTerrainProbe2D(context.Body, _terrainLayers, WallFacingDot);
        }

        /// <summary>공격 시작 시 점프 진행 상태를 초기화한다.</summary>
        protected sealed override void OnPrepare()
        {
            _phase = JumpPhase.Ready;
            PrepareLeap();
        }

        // 도약 종류별 시작 지점을 정한다.
        protected virtual void PrepareLeap() { }

        /// <summary>실제 착지 후 착지 모션의 종료 이벤트에서 공격을 완료한다.</summary>
        public override void OnAnimationEnd()
        {
            if (_phase == JumpPhase.Landed)
                TryComplete();
        }

        // 준비 모션에서는 이륙하고, 착지 모션에서는 일어서며 내디딘 만큼 나아간다.
        public sealed override void OnFrame(int parameter)
        {
            if (IsComplete)
                return;
            if (_phase == JumpPhase.Ready)
                StartLeap();
            else if (_phase == JumpPhase.Landed)
                StepForward(_landingAdvance);
        }

        protected abstract void StartLeap();
        protected abstract void OnLanded();

        // 다음 이륙 전까지 착지 모션을 유지한다.
        protected void WaitForNextLeap(float seconds)
        {
            _phase = JumpPhase.Waiting;
            _wait = seconds;
        }

        // 한 번의 비행에 필요한 이동량과 판정 상태를 설정한다.
        protected void Launch(float goalX, float impulse)
        {
            _elapsed = 0f;
            _leftGround = false;
            Rigidbody2D body = _context.Body.attachedRigidbody;
            _goalX = goalX;
            float deltaX = _goalX - body.position.x;
            _direction = Mathf.Sign(deltaX == 0f ? _context.Owner.localScale.x : deltaX);
            _horizontalSpeed = Mathf.Abs(deltaX) / GetTravelTime(body, impulse);
            _phase = JumpPhase.Airborne;
            Motor.Jump(impulse);
            _context.SetJumpAirborne(true);
        }

        // 공격 착지에서만 타격과 후속 공격을 실행한다.
        protected void StrikeOnLanding()
        {
            ApplyHit();
            ExecuteFollowUp();
            ShakeCameraOnLanding();
        }

        private void ShakeCameraOnLanding()
        {
            Managers.Instance.Camera.Shake(_hitFeedback.BossLandingShake);
        }

        /// <summary>착지 전에 목표 X에 도달하도록 예상 체공 시간에서 물리 스텝 한 번을 뺀다.</summary>
        private static float GetTravelTime(Rigidbody2D body, float impulse)
        {
            float gravity = -Physics2D.gravity.y * body.gravityScale;
            float flightTime = 2f * (impulse / body.mass) / gravity;
            return Mathf.Max(Time.fixedDeltaTime, flightTime - Time.fixedDeltaTime);
        }

        /// <summary>도약 중 이동과 실제 착지를 처리하고 미착지 시간 초과를 별도 결과로 기록한다.</summary>
        public override void FixedExecute(float deltaTime)
        {
            if (_phase == JumpPhase.Waiting)
            {
                _wait -= deltaTime;
                if (_wait > 0.00001f)
                    return;
                StartLeap();
            }

            if (_phase != JumpPhase.Airborne || IsComplete)
                return;

            _elapsed += deltaTime;
            _leftGround |= !_context.Ground.IsGrounded;
            if (_leftGround && Motor.VerticalVelocity <= 0f && _terrain.HasFloorContact())
            {
                _phase = JumpPhase.Landed;
                Motor.StopHorizontal();
                _context.SetTravelLanding(IsTravelLeap);
                _context.SetJumpAirborne(false);
                OnLanded();
                return;
            }

            if (_elapsed >= _landingTimeout)
            {
                Motor.StopHorizontal();
                TryFinish(BossAttackResult.LandingTimedOut);
                return;
            }

            MoveTowardsGoal(deltaTime);
        }

        /// <summary>공격 종료 또는 중단 시 공통 정리를 실행하고 공중 모션을 해제한다.</summary>
        public override void End()
        {
            base.End();
            _context.SetJumpAirborne(false);
        }

        /// <summary>이번 물리 스텝에서 목표와 벽 중 더 가까운 지점까지 이동한다.</summary>
        private void MoveTowardsGoal(float deltaTime)
        {
            Vector2 forward = Vector2.right * _direction;
            float currentX = _context.Body.attachedRigidbody.position.x;
            float remaining = Mathf.Max(0f, (_goalX - currentX) * _direction);
            float stepDistance = Mathf.Min(remaining, _horizontalSpeed * deltaTime);
            if (stepDistance > 0f)
                stepDistance = _terrain.WallDistance(forward, stepDistance);
            Motor.Move(forward, stepDistance / deltaTime);
        }
    }
}
