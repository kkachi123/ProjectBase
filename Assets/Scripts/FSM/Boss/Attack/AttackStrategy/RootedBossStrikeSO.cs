namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Player 쪽 손으로 치고, 클립이 알려 주는 구간마다 정한 범위를 판정한다.</summary>
    /// <remarks>클립의 타격 이벤트가 지금 판정할 타격 목록의 번호를 알린다. 음수는 판정을 끝낸다.</remarks>
    [CreateAssetMenu(menuName = "Boss/Rooted/Strike")]
    public sealed class RootedBossStrikeSO : BossAttackSO, IAttackBoxSource
    {
        private const int Closed = -1;

        [SerializeField, Tooltip("켜면 판정하는 동안 계속 맞힙니다. 맞는 간격은 피격 대상의 무적 시간이 정합니다.")]
        private bool _hitsRepeatedly;

        [Header("넉백")]
        [SerializeField, Min(0f), Tooltip("적중했을 때 피격 대상의 기본 넉백에 곱하는 값입니다.")]
        private float _knockbackMultiplier = 1f;
        [SerializeField, Tooltip("오른손 기준으로 밀어내는 방향입니다. 왼손은 좌우를 뒤집습니다. 0이면 보스에서 바깥으로 밀어냅니다. 맞는 쪽이 위로 0.5를 더하므로 낮게 날리려면 Y를 음수로 둡니다.")]
        private Vector2 _pushDirection;

        [Header("적중했을 때")]
        [SerializeField, Tooltip("맞은 Player를 따라다니는 이펙트입니다. 재생이 끝나면 스스로 제거되어야 합니다. 비우면 띄우지 않습니다.")]
        private ParticleSystem _hitParticles;

        [Header("첫 판정이 시작될 때")]
        [SerializeField] private SoundCue _impactSound;
        [SerializeField, Tooltip("충격 그림이 클립에 들어 있는 공격은 비워 둡니다.")]
        private ParticleSystem _impactParticles;
        [SerializeField, Tooltip("보스 가운데에서 치는 손 쪽으로 잰 자리입니다.")]
        private Vector2 _impactOffset;

        private Transform _owner;
        private TwoHandedBossAnimator _animator;
        private AgentMeleeHitHandler2D _hitHandler;
        private BossEncounter _encounter;
        private ParticleSystem _activeHitParticles;
        private int _window;
        private bool _hasLanded;

        AttackBoxOffsetMode IAttackBoxSource.BoxOffsetMode => AttackBoxOffsetMode.MirrorHorizontal;

        private protected override void OnInitialize(BossAttackContext context)
        {
            _owner = context.Owner;
            _animator = _owner.GetComponent<TwoHandedBossAnimator>();
            _hitHandler = _owner.GetComponent<AgentMeleeHitHandler2D>();
            _encounter = context.Encounter;
        }

        protected override void OnBegin(float direction)
        {
            _window = Closed;
            _hasLanded = false;
            _animator.SetRightHand(direction > 0f);
        }

        public override void OnFrame(int parameter)
        {
            _window = parameter;
            if (_window == 0)
                PlayImpact();

            if (_window == Closed)
                _hitHandler.ClearPreview();
            else
                TryHit();
        }

        public override void FixedExecute(float deltaTime)
        {
            if (_window != Closed)
                TryHit();
            if (_activeHitParticles != null)
                _activeHitParticles.transform.position = _encounter.PlayerPosition;
        }

        public override void OnAnimationEnd() => TryComplete();

        public override void End()
        {
            _hitHandler.ClearPreview();
            if (_activeHitParticles != null)
                Destroy(_activeHitParticles.gameObject);
        }

        private Vector2? PushDirection => _pushDirection == Vector2.zero
            ? null
            : new Vector2(_pushDirection.x * AttackDirection, _pushDirection.y);

        private void TryHit()
        {
            AttackHitData hit = Hits[_window];
            // 거인은 돌아서지 않으므로 범위만 치는 손 쪽으로 옮긴다.
            hit.offset.x *= AttackDirection;
            _hitHandler.SetPreviewData(hit);
            if (_hasLanded && !_hitsRepeatedly)
                return;

            if (!_hitHandler.PerformAttack(hit, _knockbackMultiplier, pushDirection: PushDirection))
                return;

            _hasLanded = true;
            if (_hitParticles != null)
                _activeHitParticles = Instantiate(_hitParticles, _encounter.PlayerPosition, Quaternion.identity);
        }

        private void PlayImpact()
        {
            Managers.Instance.Sound.Play(_impactSound);
            if (_impactParticles != null)
                SpawnImpactParticles();
            ExecuteFollowUp();
        }

        private void SpawnImpactParticles()
        {
            Vector3 position = _owner.position + new Vector3(_impactOffset.x * AttackDirection, _impactOffset.y);
            Instantiate(_impactParticles, position, Quaternion.Euler(0f, AttackDirection < 0f ? 180f : 0f, 0f));
        }
    }
}
