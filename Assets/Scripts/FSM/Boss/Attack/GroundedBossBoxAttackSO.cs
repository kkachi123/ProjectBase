namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지상 보스의 방향 정렬·사각형 타격·전진·중단 정리.</summary>
    public abstract class GroundedBossBoxAttackSO : BossAttackSO, IAttackBoxSource
    {
        [Tooltip("사각형 타격을 적용하는 순간 재생합니다. 적중 여부와 관계없이 납니다.")]
        [SerializeField] private SoundCue _impactSound;
        [SerializeField] private ParticleSystem _impactParticles;
        [SerializeField] private Vector2 _impactOffset;

        AttackBoxOffsetMode IAttackBoxSource.BoxOffsetMode => AttackBoxOffsetMode.MirrorHorizontal;

        protected AgentMeleeHitHandler2D HitHandler { get; private set; }
        protected GroundedMotor2D Motor { get; private set; }
        private protected BossEncounter Encounter { get; private set; }
        private bool _hitApplied;

        // 지상 이동과 타격 부품을 연결한 뒤 개별 공격을 초기화한다.
        private protected sealed override void OnInitialize(BossAttackContext context)
        {
            var grounded = (GroundedBossAttackContext)context;
            Motor = grounded.Motor;
            HitHandler = grounded.HitHandler;
            Encounter = grounded.Encounter;
            InitializeGrounded(grounded);
        }

        private protected virtual void InitializeGrounded(GroundedBossAttackContext context) { }

        protected sealed override void OnBegin(float direction)
        {
            Motor.Move(Vector2.right * direction, 0f);
            HitHandler.SetPreviewData(FirstHit);
            _hitApplied = false;
            OnPrepare();
        }

        protected virtual void OnPrepare() { }

        protected void ApplyHit()
        {
            HitHandler.PerformAttack(FirstHit);
            PlayImpact();
        }

        /// <summary>이번 공격에서 아직 타격하지 않았고 완료 전이면 사각형 타격을 한 번 적용한다.</summary>
        /// <returns>이번 호출에서 타격을 적용했으면 true.</returns>
        protected bool TryApplyHitOnce(float knockbackMultiplier = 1f, bool pushHorizontally = false)
        {
            if (_hitApplied || IsComplete)
                return false;

            _hitApplied = true;
            HitHandler.PerformAttack(FirstHit, knockbackMultiplier, pushHorizontally);
            PlayImpact();
            return true;
        }

        /// <summary>모션에서 내디딘 만큼 보는 쪽으로 몸을 옮긴다. 전투 구역은 벗어나지 않는다.</summary>
        protected void StepForward(float distance)
        {
            Transform body = Motor.transform;
            Motor.WarpToX(Encounter.ClampX(body.position.x + distance * body.localScale.x));
        }

        /// <summary>타격음과 함께 지정된 지면 파편을 공격 방향에 맞춰 한 번 재생한다.</summary>
        private void PlayImpact()
        {
            Managers.Instance.Sound.Play(_impactSound);
            if (_impactParticles != null)
                SpawnParticles(_impactParticles, _impactOffset);
        }

        /// <summary>보스 원점에서 보는 쪽으로 offset만큼 떨어진 자리에 입자를 한 번 띄운다.</summary>
        protected void SpawnParticles(ParticleSystem particles, Vector2 offset)
        {

            Vector3 position = Motor.transform.position;
            position.x += offset.x * Motor.transform.localScale.x;
            position.y += offset.y;
            Instantiate(particles, position, Quaternion.identity);
        }

        // 공격 종료 시 수평 이동과 판정 미리보기를 정리한다.
        public override void End()
        {
            Motor.StopHorizontal();
            HitHandler.ClearPreview();
        }
    }
}
