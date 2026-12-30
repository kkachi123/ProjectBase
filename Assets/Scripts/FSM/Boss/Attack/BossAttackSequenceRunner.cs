namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>보스 한 개체의 패턴 선택, 진행과 재사용 시각을 관리한다.</summary>
    internal sealed class BossAttackSequenceRunner
    {
        private readonly List<BossAttackSequenceSO> _sequences = new();
        private readonly List<BossAttackSequenceSO> _eligible = new();
        private readonly float _attackInterval;
        private BossAttackSequenceSO _current;
        private BossAttackSO _lastFirstAttack;
        private int _stepIndex;
        private float _readyAt;

        /// <summary>보스 개체에 적용할 공통 공격 재개 간격을 받는다.</summary>
        public BossAttackSequenceRunner(float attackInterval) => _attackInterval = attackInterval;

        public bool HasSequence => _current != null;

        /// <summary>원본 패턴의 순서와 선택 조건을 읽기 전용으로 참조한다.</summary>
        public void Add(BossAttackSequenceSO sequence) => _sequences.Add(sequence);

        /// <summary>진행 중인 패턴이 있거나 공통 회복이 끝나고 거리와 페이즈에 맞는 패턴이 있는지 확인한다.</summary>
        public bool CanPrepareStep(BossAttackRange range, BossPhase phase, float now) =>
            HasSequence || now >= _readyAt && _sequences.Exists(sequence => IsAvailable(sequence, range, phase));

        /// <summary>새 패턴만 거리와 페이즈로 선택하고 현재 단계의 장착 원본을 반환한다.</summary>
        public BossAttackSO PrepareStep(BossAttackRange range, BossPhase phase, float now)
        {
            if (!HasSequence)
            {
                if (now < _readyAt)
                    return null;

                CollectCandidates(range, phase, false);
                if (_eligible.Count == 0)
                    CollectCandidates(range, phase, true);
                if (_eligible.Count == 0)
                    return null;

                int index = _eligible.Count == 1 ? 0 : Random.Range(0, _eligible.Count);
                _current = _eligible[index];
            }

            return _current.Steps[_stepIndex];
        }

        /// <summary>현재 페이즈와 거리에서 첫 공격이 다른 패턴을 우선하고 대안이 없으면 반복을 허용한다.</summary>
        private void CollectCandidates(BossAttackRange range, BossPhase phase, bool allowRepeat)
        {
            _eligible.Clear();
            foreach (var sequence in _sequences)
                if (IsAvailable(sequence, range, phase) &&
                    (allowRepeat || sequence.Steps[0] != _lastFirstAttack))
                    _eligible.Add(sequence);
        }

        private static bool IsAvailable(BossAttackSequenceSO sequence, BossAttackRange range, BossPhase phase) =>
            (sequence.Phases & phase) != 0 && (sequence.Ranges & range) != 0;

        /// <summary>첫 단계가 실제로 시작될 때 다음 선택에 사용할 공격 원본을 기억한다.</summary>
        public void BeginStep()
        {
            if (_stepIndex == 0)
                _lastFirstAttack = _current.Steps[0];
        }

        /// <summary>종료 결과에 따라 다음 단계로 넘어가거나 패턴을 마친다.</summary>
        public void EndStep(BossAttackResult result, float finishedAt)
        {
            if (!HasSequence)
                return;

            _stepIndex++;
            if (result == BossAttackResult.LandingTimedOut || _stepIndex == _current.Steps.Count)
            {
                Cancel();
                StartRecovery(finishedAt);
            }
        }

        /// <summary>직전 첫 공격과 공통 회복 시각을 유지하고 진행 정보만 비운다.</summary>
        public void Cancel()
        {
            _current = null;
            _stepIndex = 0;
        }

        /// <summary>패턴 또는 그로기 종료 시각을 기준으로 다음 공격 가능 시각을 정한다.</summary>
        public void StartRecovery(float now) => _readyAt = now + _attackInterval;
    }
}
