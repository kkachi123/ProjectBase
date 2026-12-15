namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>패턴의 원본 SO를 장착 슬롯에 연결하고 각 단계의 실행을 전달한다.</summary>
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
        [SerializeField] private BossAttackSequenceSO[] _attackSequences = Array.Empty<BossAttackSequenceSO>();
        [SerializeField, Min(0f)] private float _attackInterval = 0.8f;

        private readonly Dictionary<BossAttackSO, EquippedAttack> _slots = new();

#if UNITY_EDITOR
        private readonly List<(string Label, BossAttackSO Attack)> _runtimeAttacksForGizmo = new();
#endif

        private ICombatAnimation _animation;
        private BossAttackContext _context;
        private BossAttackSequenceRunner _sequenceRunner;
        private float _direction;

        internal bool HasSequence => _sequenceRunner.HasSequence;
        internal bool IsComplete => ActiveAttack.IsComplete;

        /// <summary>공격 원본마다 실행 슬롯을 준비하고 유효한 패턴을 개체에 등록한다.</summary>
        internal void Initialize(ICombatAnimation animation, BossAttackContext context)
        {
            _animation = animation;
            _context = context;
            _sequenceRunner = new BossAttackSequenceRunner(_attackInterval);

            var configuredSources = new HashSet<BossAttackSO>();
            var duplicateSources = new HashSet<BossAttackSO>();
            foreach (var definition in _attackDefinitions)
                if (definition.Attack != null && !configuredSources.Add(definition.Attack))
                    duplicateSources.Add(definition.Attack);

            foreach (var definition in _attackDefinitions)
            {
                var source = definition.Attack;
                if (source == null || duplicateSources.Contains(source) || !source.CanEquip(context))
                    continue;

                var slot = RegisterAttackSlot(source, definition.AnimatorAttackType);
                _slots.Add(source, slot);
                slot.Attack.Initialize(context);
#if UNITY_EDITOR
                _runtimeAttacksForGizmo.Add((source.name, slot.Attack));
#endif
            }

            foreach (var sequence in _attackSequences)
                if (sequence != null)
                    RegisterSequence(sequence);

#if UNITY_EDITOR
            if (!_sequenceRunner.HasRegisteredSequence)
                Debug.LogWarning("보스 공격 설정 확인 필요: 등록된 공격 패턴이 없습니다.", this);
#endif
        }

        /// <summary>유효한 단계의 순서를 복사하고 첫 공격 사거리로 패턴을 등록한다.</summary>
        private void RegisterSequence(BossAttackSequenceSO sequence)
        {
            var sources = sequence.Steps;
            if (sources.Count == 0)
                return;

            var steps = new BossAttackSO[sources.Count];
            for (int i = 0; i < steps.Length; i++)
            {
                var source = sources[i];
                if (source == null || !_slots.ContainsKey(source))
                    return;

                steps[i] = source;
            }

            _sequenceRunner.Add(steps, _slots[steps[0]].Attack.MaxAttackDistance, sequence.Cooldown);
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

        /// <summary>지금 사용할 패턴의 첫 공격 사거리까지 접근할지 확인한다.</summary>
        internal bool CanApproach(float distance, float now) => _sequenceRunner.CanApproach(distance, now);

        /// <summary>패턴 단계의 장착 슬롯과 이번 실행 방향을 예약한다.</summary>
        internal bool TryPrepareAttack(float distance, float direction, float now)
        {
            var source = _sequenceRunner.PrepareStep(distance, now);
            if (source == null)
                return false;

            PrepareAttack(_slots[source]);
            _direction = direction;
            return true;
        }

        /// <summary>상태 전이 전에 사망과 대상 상실에 따른 취소 및 구역 이탈을 처리한다.</summary>
        internal void UpdateSequence(float now)
        {
            if (!HasSequence)
                return;

            if (_context.Health.IsDead.Value || !_context.Encounter.HasLivingPlayer)
                CancelSequence();
            else if (!_context.Encounter.HasPlayerInArena)
                _sequenceRunner.LeaveArena(now);
        }

        /// <summary>현재 패턴과 아직 실행하지 않은 공격 예약을 취소한다.</summary>
        internal void CancelSequence()
        {
            _sequenceRunner.Cancel();
            ClearPreparedAttack();
        }

        /// <summary>현재 단계를 시작하고 슬롯의 Animator 타입과 방향을 적용한다.</summary>
        protected override void OnBeginAttack(EquippedAttack attack)
        {
            _sequenceRunner.BeginStep();
            _animation.SetAttackType(attack.AnimatorAttackType);
            attack.Attack.Begin(_direction);
        }

        /// <summary>공격의 결과와 종료 시각을 Runner에 전달한다.</summary>
        protected override void OnEndAttack(EquippedAttack attack) =>
            _sequenceRunner.EndStep(attack.Attack.Result, attack.Attack.FinishedAt);

        /// <summary>복제본을 정리한 뒤 슬롯과 패턴의 실행 참조를 비운다.</summary>
        protected override void ClearRuntimeReferences()
        {
            base.ClearRuntimeReferences();
            _animation = null;
            _context = null;
            _slots.Clear();
            _sequenceRunner = null;
#if UNITY_EDITOR
            _runtimeAttacksForGizmo.Clear();
#endif
        }
    }
}
