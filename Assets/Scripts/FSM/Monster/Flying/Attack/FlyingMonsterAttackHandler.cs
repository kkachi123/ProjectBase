namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>비행 공격 선택·간격·개체별 실행 수명.</summary>
    [DisallowMultipleComponent]
    public class FlyingMonsterAttackHandler : MonoBehaviour, IAttackLoadoutSource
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
        private readonly List<FlyingMonsterAttackSO> _attacks = new();
        private readonly List<FlyingMonsterAttackSO> _eligible = new();
        private readonly HashSet<FlyingMonsterAttackSO> _retreatAttacks = new();
        private FlyingMonsterAttackContext _context;
        private FlyingMonsterTargetHandler _target;
        private FlyingMonsterAttackSO _pending;
        private FlyingMonsterAttackSO _active;
        private float _nextAttackTime;
        private float _completedInterval;
        public bool Completed => _active.Completed;
        public bool RetreatAfterAttack => _retreatAttacks.Contains(_active);
        public float ClosestAttackDistance { get; private set; }

        // 장착된 공격 원본 조회.
        IEnumerable<(ScriptableObject Asset, string Label)> IAttackLoadoutSource.GetEquippedAttacks()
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
                var attack = UnityEngine.Object.Instantiate(definition.Attack);
                attack.name = definition.Attack.name + " (Runtime)";
                attack.hideFlags = HideFlags.DontSave;
                attack.Initialize(_context, definition.AnimatorAttackType);
                _attacks.Add(attack);
                if (definition.RetreatAfterAttack) _retreatAttacks.Add(attack);
                ClosestAttackDistance = Mathf.Min(ClosestAttackDistance, attack.AttackDistance);
            }
        }

        // 거리·간격에 맞는 전략 중 하나 선택.
        public bool TryPrepareAttack()
        {
            if (!_target.HasValidTarget || Time.time < _nextAttackTime) return false;
            float distance = Vector2.Distance(_context.Owner.position, _target.Root.position);
            _eligible.Clear();
            foreach (var attack in _attacks)
                if (distance <= attack.AttackDistance) _eligible.Add(attack);
            if (_eligible.Count == 0) return false;
            _pending = _eligible[UnityEngine.Random.Range(0, _eligible.Count)];
            return true;
        }

        public void BeginAttack()
        {
            _active = _pending;
            _pending = null;
            _context.Target = _target.BodyCollider;
            Vector2 direction = ((Vector2)_target.Root.position - (Vector2)_context.Owner.position).normalized;
            if (direction == Vector2.zero) direction = _context.Owner.localScale.x >= 0 ? Vector2.right : Vector2.left;
            _active.Begin(direction);
        }

        public void Execute(float deltaTime) => _active.Execute(deltaTime);
        public void FixedExecute(float deltaTime) => _active.FixedExecute(deltaTime);
        public void OnFrame(int parameter) => _active.OnFrame(parameter);

        // 종료된 공격의 간격을 보관하고 후퇴가 없으면 즉시 적용.
        public void OnAnimationEnd()
        {
            _active.OnAnimationEnd();
            if (!_active.Completed) return;
            _completedInterval = _active.AttackInterval;
            if (!RetreatAfterAttack) StartCooldown();
        }

        public void StartCooldown() => _nextAttackTime = Time.time + _completedInterval;

        public float WallDistance(Vector2 direction, float distance) => _context.WallDistance(direction, distance);

        public void EndAttack()
        {
            _active.End();
            _active = null;
        }

        public void Dispose()
        {
            foreach (var attack in _attacks) UnityEngine.Object.Destroy(attack);
            _attacks.Clear();
            _eligible.Clear();
            _retreatAttacks.Clear();
            _active = null;
            _pending = null;
        }
    }
}
