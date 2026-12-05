namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>비행 공격 장착·실행과 후퇴에 따른 간격 적용.</summary>
    [DisallowMultipleComponent]
    public class FlyingMonsterAttackHandler : EnemyAttackHandler<FlyingMonsterAttackSO>, IAttackLoadoutSource
    {
        [Serializable]
        public struct AttackDefinition
        {
            public int AnimatorAttackType;
            public FlyingMonsterAttackSO Attack;
            [Tooltip("공격 완료 후 대상이 유효하면 후퇴합니다. 후퇴에 진입하면 그 상태가 끝날 때 공격 간격을 적용합니다.")]
            public bool RetreatAfterAttack;
        }

        [Header("장착 공격")]
        [SerializeField] private AttackDefinition[] _attackDefinitions = Array.Empty<AttackDefinition>();
        [Header("공격 판정과 표시")]
        [Tooltip("돌진·사각형 타격·투사체에서 피해 대상을 찾을 레이어입니다.")]
        [SerializeField] private LayerMask _targetMask;
        [Tooltip("돌진과 후퇴 중 몸통 이동을 막는 지형 레이어입니다.")]
        [SerializeField] private LayerMask _obstacleMask;
        [Tooltip("돌진 경로, 사각형 타격 범위, 투사체 조준선을 표시하는 컴포넌트입니다.")]
        [SerializeField] private AttackRangeIndicator2D _indicator;
        private readonly HashSet<FlyingMonsterAttackSO> _retreatAttacks = new();
        private readonly AttackCooldown _cooldown = new();
        private FlyingMonsterAttackContext _context;
        private FlyingMonsterTargetHandler _target;
        // 후퇴 중에는 ActiveAttack이 정리된 상태이므로 직전 공격의 간격을 따로 보관한다.
        private float _completedInterval;
        public bool Completed => ActiveAttack.Completed;
        public bool RetreatAfterAttack => _retreatAttacks.Contains(ActiveAttack);
        /// <summary>공격을 대기하는 Chase가 접근할 장착 공격의 최단 사거리.</summary>
        public float ClosestAttackDistance { get; private set; }

        // 장착된 공격 원본 조회.
        IEnumerable<(AgentAttackSO Asset, string Label)> IAttackLoadoutSource.GetEquippedAttacks()
        {
            foreach (AttackDefinition definition in _attackDefinitions)
                if (definition.Attack != null)
                    yield return (definition.Attack, definition.Attack.name);
        }

        // 원본 SO를 개체별 실행 복제본으로 연결.
        public void Initialize(Transform owner, FlyingMotor2D motor, FlyingMovementHandler2D movement,
            FlyingMonsterAnimator animator, FlyingMonsterTargetHandler target)
        {
            _target = target;
            _context = new FlyingMonsterAttackContext(owner, motor, movement, animator, _indicator, _targetMask, _obstacleMask);
            ClosestAttackDistance = float.PositiveInfinity;
            foreach (var definition in _attackDefinitions)
            {
                var attack = RegisterAttack(definition.Attack, definition.AnimatorAttackType, _cooldown);
                attack.Initialize(_context, definition.AnimatorAttackType);
                if (definition.RetreatAfterAttack) _retreatAttacks.Add(attack);
                ClosestAttackDistance = Mathf.Min(ClosestAttackDistance, attack.MaxAttackDistance);
            }
        }

        public bool TryPrepareAttack() => _target.HasValidTarget &&
            TryPrepareAttack(Vector2.Distance(_context.Owner.position, _target.Root.position), Time.time);

        /// <summary>시작 시점의 대상 Collider와 XY 방향을 전략에 넘긴다.</summary>
        protected override void OnBeginAttack(EquippedAttack attack)
        {
            _context.Target = _target.BodyCollider;
            Vector2 direction = ((Vector2)_target.Root.position - (Vector2)_context.Owner.position).normalized;
            if (direction == Vector2.zero) direction = _context.Owner.localScale.x >= 0 ? Vector2.right : Vector2.left;
            attack.Attack.Begin(direction);
        }

        // 종료된 공격의 간격을 보관하고 후퇴가 없으면 즉시 적용.
        public override void OnAnimationEnd()
        {
            base.OnAnimationEnd();
            if (!ActiveAttack.Completed) return;
            _completedInterval = ActiveAttack.AttackInterval;
            if (!RetreatAfterAttack) StartCooldown();
        }

        public void StartCooldown() => StartCooldown(_cooldown, _completedInterval, Time.time);

        public float WallDistance(Vector2 direction, float distance) => _context.WallDistance(direction, distance);

        protected override void ClearRuntimeReferences()
        {
            base.ClearRuntimeReferences();
            _retreatAttacks.Clear();
            _context = null;
            _target = null;
        }
    }
}
