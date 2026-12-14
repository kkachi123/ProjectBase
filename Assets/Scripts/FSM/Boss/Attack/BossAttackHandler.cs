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
        private BossAttackSequenceRunner _sequenceRunner;
        private float _direction;

        internal bool HasSequence => _sequenceRunner.HasSequence;
        internal bool IsComplete => ActiveAttack.IsComplete;

        /// <summary>공격 원본마다 실행 슬롯을 준비하고 유효한 패턴을 개체에 등록한다.</summary>
        internal void Initialize(ICombatAnimation animation, BossAttackContext context)
        {
            _animation = animation;
            _sequenceRunner = new BossAttackSequenceRunner(_attackInterval);
            foreach (var definition in _attackDefinitions)
            {
                var source = definition.Attack;
                if (source == null || !source.CanEquip(context))
                    continue;

                if (_slots.ContainsKey(source))
                {
                    _slots[source] = null;
                    continue;
                }

                var slot = RegisterSlot(source, definition.AnimatorAttackType);
                _slots.Add(source, slot);
                slot.Attack.Initialize(context);
#if UNITY_EDITOR
                _runtimeAttacksForGizmo.Add((source.name, slot.Attack));
#endif
            }

            foreach (var sequence in _attackSequences)
                if (sequence != null)
                    RegisterSequence(sequence);
        }

        /// <summary>유효한 단계의 순서를 복사하고 첫 공격 사거리로 패턴을 등록한다.</summary>
        private void RegisterSequence(BossAttackSequenceSO sequence)
        {
            if (sequence.Steps.Count == 0)
                return;

            var steps = new BossAttackSO[sequence.Steps.Count];
            for (int i = 0; i < steps.Length; i++)
            {
                var source = sequence.Steps[i];
                if (source == null || !_slots.TryGetValue(source, out var slot) || slot == null)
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

        /// <summary>실행 중인 모션의 종료 시점에 맞춰 구역 이탈을 Runner에 전달한다.</summary>
        internal void LeaveArena(float now) => _sequenceRunner.LeaveArena(now);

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
#if UNITY_EDITOR
            _runtimeAttacksForGizmo.Clear();
#endif
        }
    }
}
