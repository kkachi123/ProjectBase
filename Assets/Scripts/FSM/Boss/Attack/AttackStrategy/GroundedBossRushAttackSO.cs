namespace ProjectRE
{
    using UnityEngine;

    /// <summary>겨눈 뒤 전투 구역 끝까지 달리고 찌르기로 미끄러져 멈춘다. 한 번 달릴 때 한 번만 맞힌다.</summary>
    /// <remarks>타격 목록의 첫 항목은 달리는 동안, 둘째 항목은 찌른 채 미끄러지는 동안 쓴다.</remarks>
    [CreateAssetMenu(menuName = "Boss/Grounded/Rush Attack")]
    public sealed class GroundedBossRushAttackSO : GroundedBossBoxAttackSO
    {
        // 값은 Animator의 공격 단계와 같다.
        private enum RushPhase
        {
            Ready,
            Run,
            Thrust
        }

        [Header("돌진")]
        [SerializeField, Min(0.1f)] private float _runSpeed = 14f;
        [SerializeField, Min(0.1f), Tooltip("찌르기 시작부터 멈출 때까지 미끄러지는 거리입니다.")]
        private float _slideDistance = 2.7f;
        [SerializeField, Min(0f), Tooltip("찌르기 모션의 타격 이벤트에서 몸을 앞으로 옮기는 거리입니다. 시트의 기준점도 그 장부터 같은 거리만큼 옮겨 둡니다.")]
        private float _advanceDistance;
        [SerializeField, Min(0f), Tooltip("공격이 끝나고 섰을 때 구역 끝에서 떨어진 거리입니다. 칼끝이 벽을 넘지 않게 합니다.")]
        private float _endMargin;
        [SerializeField, Min(0f), Tooltip("보는 쪽으로 달릴 거리가 이 값보다 짧으면 반대쪽으로 달립니다.")]
        private float _minRunDistance = 3f;
        [SerializeField, Tooltip("달리기 시작할 때 재생합니다.")]
        private SoundCue _runSound;
        [Header("먼지")]
        [SerializeField, Tooltip("박차고 나갈 때와 멈춰 설 때 띄웁니다.")]
        private ParticleSystem _kickDust;
        [SerializeField, Tooltip("박찬 발의 자리입니다.")]
        private Vector2 _kickOffset;
        [SerializeField, Tooltip("멈춰 설 때 버틴 발의 자리입니다.")]
        private Vector2 _brakeOffset;
        [SerializeField, Tooltip("달리는 동안 지나온 자리에 남깁니다.")]
        private ParticleSystem _trailDust;
        [SerializeField, Min(0.1f)] private float _trailSpacing = 3.4f;

        private GroundedBossAttackContext _context;
        private RushPhase _phase;
        private float _direction;
        private float _thrustX;
        private float _speed;
        private float _trailX;
        private bool _hasLanded;

        private float DistanceToThrust => (_thrustX - Motor.transform.position.x) * _direction;

        private protected override void InitializeGrounded(GroundedBossAttackContext context) => _context = context;

        protected override void OnPrepare()
        {
            _hasLanded = false;
            _speed = 0f;
            SetPhase(RushPhase.Ready);
            Aim(AttackDirection);
            if (DistanceToThrust < _minRunDistance)
                Aim(-AttackDirection);
        }

        // 겨눔이 끝나면 달리고, 찌르기가 끝나면 공격을 마친다.
        public override void OnAnimationEnd()
        {
            if (_phase == RushPhase.Thrust)
            {
                TryComplete();
                return;
            }

            _speed = _runSpeed;
            SetPhase(RushPhase.Run);
            Managers.Instance.Sound.Play(_runSound);
            SpawnParticles(_kickDust, _kickOffset);
            LeaveTrail();
        }

        // 버틴 발 쪽으로 몸을 끌어와 선다.
        public override void OnFrame(int parameter) => StepForward(_advanceDistance);

        public override void FixedExecute(float deltaTime)
        {
            if (_speed <= 0f)
                return;

            if (_phase == RushPhase.Run && DistanceToThrust <= 0f)
                SetPhase(RushPhase.Thrust);
            if (_phase == RushPhase.Thrust)
                _speed = Mathf.Max(0f, _speed - _runSpeed * _runSpeed / (2f * _slideDistance) * deltaTime);

            Motor.Move(Vector2.right * _direction, _speed);
            if (_speed <= 0f)
                SpawnParticles(_kickDust, _brakeOffset);
            else if (_phase == RushPhase.Run && Mathf.Abs(Motor.transform.position.x - _trailX) >= _trailSpacing)
                LeaveTrail();

            if (!_hasLanded)
                _hasLanded = HitHandler.PerformAttack(Hits[_phase == RushPhase.Run ? 0 : 1]);
        }

        private void LeaveTrail()
        {
            _trailX = Motor.transform.position.x;
            SpawnParticles(_trailDust, Vector2.zero);
        }

        // 달릴 쪽을 보고, 멈춰 설 자리에서 거꾸로 재어 찌르기를 시작할 자리를 정한다.
        private void Aim(float direction)
        {
            _direction = direction;
            Motor.Move(Vector2.right * direction, 0f);
            float end = direction > 0f ? Encounter.MaxX : Encounter.MinX;
            _thrustX = end - direction * (_endMargin + _advanceDistance + _slideDistance);
        }

        private void SetPhase(RushPhase phase)
        {
            _phase = phase;
            _context.SetAttackStep((int)phase);
        }
    }
}
