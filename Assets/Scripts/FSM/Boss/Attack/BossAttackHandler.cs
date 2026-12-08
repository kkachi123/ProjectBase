namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>보스 공격을 장착하고 완료된 공격의 쿨타임을 시작한다.</summary>
    [DisallowMultipleComponent]
    public sealed class BossAttackHandler : EnemyAttackHandler<BossAttackSO>, IAttackLoadoutSource
    {
        [Serializable]
        private struct AttackDefinition
        {
            public int AnimatorAttackType;
            public BossAttackSO Attack;
        }

        [SerializeField] private AttackDefinition[] _attackDefinitions = Array.Empty<AttackDefinition>();

#if UNITY_EDITOR
        private readonly List<(string Label, BossAttackSO Attack)> _runtimeAttacksForGizmo = new();
#endif

        private ICombatAnimation _animation;
        private BossAttackContext _context;
        private Health _health;
        private float _direction;
        private float _activeDirection;
        private bool _completedByAnimation;

        internal bool IsComplete => ActiveAttack.IsComplete;

        internal void Initialize(ICombatAnimation animation, BossAttackContext context)
        {
            _animation = animation;
            _context = context;
            _health = context.Owner.GetComponent<Health>();
            foreach (var definition in _attackDefinitions)
            {
                var source = definition.Attack;
                if (source == null || !source.CanEquip(context))
                    continue;

                var runtime = RegisterAttack(source, definition.AnimatorAttackType, new AttackCooldown());
                runtime.Initialize(context);
#if UNITY_EDITOR
                _runtimeAttacksForGizmo.Add((source.name, runtime));
#endif
            }
        }

        IEnumerable<(AgentAttackSO Asset, string Label)> IAttackLoadoutSource.GetEquippedAttacks()
        {
            foreach (var definition in _attackDefinitions)
                if (definition.Attack != null)
                    yield return (definition.Attack, definition.Attack.name);
        }

#if UNITY_EDITOR
        /// <summary>편집 중에는 원본, Play 중에는 실제 등록된 각 슬롯의 실행 SO를 조회한다.</summary>
        public IEnumerable<(string Label, float MaxDistance)> GetAttackRanges()
        {
            if (Application.isPlaying)
            {
                foreach (var (label, attack) in _runtimeAttacksForGizmo)
                    yield return (label, attack.MaxAttackDistance);
                yield break;
            }

            foreach (var definition in _attackDefinitions)
                if (definition.Attack != null)
                    yield return (definition.Attack.name, definition.Attack.MaxAttackDistance);
        }
#endif

        /// <summary>공격이 예약된 시점의 좌우 방향을 실행에 전달한다.</summary>
        internal bool TryPrepareAttack(float distance, float direction, float now)
        {
            if (!TryPrepareAttack(distance, now))
                return false;

            _direction = direction;
            return true;
        }

        protected override void OnBeginAttack(EquippedAttack attack)
        {
            _completedByAnimation = false;
            _activeDirection = _direction;
            _animation.SetAttackType(attack.AnimatorAttackType);
            attack.Attack.Begin(_activeDirection);
        }

        public override void OnAnimationEnd()
        {
            bool wasComplete = ActiveAttack.IsComplete;
            base.OnAnimationEnd();
            // 착지 시간 초과처럼 모션 종료 없이 완료된 공격은 후속 공격을 예약하지 않는다.
            _completedByAnimation |= !wasComplete && ActiveAttack.IsComplete;
        }

        internal void CancelFollowUp() => _completedByAnimation = false;

        protected override void OnEndAttack(EquippedAttack attack)
        {
            bool completedByAnimation = _completedByAnimation;
            CancelFollowUp();
            if (attack.Attack.IsComplete)
                StartCooldown(attack.Cooldown, attack.Attack.Cooldown, Time.time);

            if (completedByAnimation && !_health.IsDead.Value)
                attack.Attack.FollowUpAttack?.Execute(_context, _activeDirection);
        }

        protected override void ClearRuntimeReferences()
        {
            base.ClearRuntimeReferences();
            _animation = null;
            _context = null;
            _health = null;
#if UNITY_EDITOR
            _runtimeAttacksForGizmo.Clear();
#endif
        }
    }
}
