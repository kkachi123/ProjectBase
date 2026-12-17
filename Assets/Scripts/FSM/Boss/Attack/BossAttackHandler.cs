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
        [SerializeField, Min(0f)] private float _closeDistance = 6f;
        [SerializeField, Min(0f)] private float _middleDistance = 9f;
        [SerializeField, Min(0f)] private float _attackInterval = 0.8f;

        private readonly Dictionary<BossAttackSO, EquippedAttack> _slots = new();

        private ICombatAnimation _animation;
        private BossAttackSequenceRunner _sequenceRunner;
        private float _direction;

        internal bool HasSequence => _sequenceRunner.HasSequence;
        internal bool IsComplete => ActiveAttack.IsComplete;

        /// <summary>공격 원본마다 실행 슬롯을 준비하고 유효한 패턴을 개체에 등록한다.</summary>
        internal void Initialize(ICombatAnimation animation, BossAttackContext context)
        {
            _animation = animation;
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
            }

            foreach (var sequence in _attackSequences)
                if (sequence != null)
                    RegisterSequence(sequence);
        }

        /// <summary>장착된 공격의 단계 순서와 패턴 시작 구간을 등록한다.</summary>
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

            _sequenceRunner.Add(steps, sequence.Ranges);
        }

        IEnumerable<(AgentAttackSO Asset, string Label)> IAttackLoadoutSource.GetEquippedAttacks()
        {
            foreach (var definition in _attackDefinitions)
                if (definition.Attack != null)
                    yield return (definition.Attack, definition.Attack.name);
        }

#if UNITY_EDITOR
        public float CloseDistance => _closeDistance;
        public float MiddleDistance => _middleDistance;

        /// <summary>거리 구간별 표시를 위해 패턴 이름과 허용 구간을 제공한다.</summary>
        public IEnumerable<(string Label, BossAttackRange Ranges)> GetAttackRanges()
        {
            foreach (var sequence in _attackSequences)
                if (sequence != null)
                    yield return (sequence.name, sequence.Ranges);
        }
#endif

        /// <summary>수평 거리를 보스별 근거리와 중거리 상한에 따라 구분한다.</summary>
        private BossAttackRange GetRange(float distance)
        {
            if (distance <= _closeDistance)
                return BossAttackRange.Close;
            return distance <= _middleDistance ? BossAttackRange.Middle : BossAttackRange.Far;
        }

        /// <summary>거리 구간에 맞는 패턴 단계의 장착 슬롯과 이번 실행 방향을 예약한다.</summary>
        internal bool TryPrepareAttack(float distance, float direction, float now)
        {
            var source = _sequenceRunner.PrepareStep(GetRange(distance), now);
            if (source == null)
                return false;

            PrepareAttack(_slots[source]);
            _direction = direction;
            return true;
        }

        /// <summary>교전이 끝나면 전이 평가 전에 남은 패턴을 취소한다.</summary>
        internal void UpdateSequence(bool isEngaged)
        {
            if (HasSequence && !isEngaged)
                CancelSequence();
        }

        /// <summary>다른 행동이 끝난 시점부터 공통 회복을 적용한다.</summary>
        internal void StartRecovery(float now) => _sequenceRunner.StartRecovery(now);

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
            _slots.Clear();
            _sequenceRunner = null;
        }
    }
}
