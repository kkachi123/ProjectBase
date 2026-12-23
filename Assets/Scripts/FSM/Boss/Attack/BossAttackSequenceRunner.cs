namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>보스 한 개체의 패턴 선택, 진행과 재사용 시각을 관리한다.</summary>
    internal sealed class BossAttackSequenceRunner
    {
        private sealed class Sequence
        {
            public readonly IReadOnlyList<BossAttackSO> Steps;
            public readonly BossAttackRange Ranges;

            /// <summary>패턴의 단계 순서와 시작 거리 구간을 담는다.</summary>
            public Sequence(IReadOnlyList<BossAttackSO> steps, BossAttackRange ranges)
            {
                Steps = steps;
                Ranges = ranges;
            }
        }

        private readonly List<Sequence> _sequences = new();
        private readonly List<Sequence> _eligible = new();
        private readonly float _attackInterval;
        private Sequence _current;
        private BossAttackSO _lastFirstAttack;
        private int _stepIndex;
        private float _readyAt;

        /// <summary>보스 개체에 적용할 공통 공격 재개 간격을 받는다.</summary>
        public BossAttackSequenceRunner(float attackInterval) => _attackInterval = attackInterval;

        public bool HasSequence => _current != null;

        /// <summary>패턴의 공격 순서와 시작 가능한 거리 구간을 등록한다.</summary>
        public void Add(IReadOnlyList<BossAttackSO> steps, BossAttackRange ranges)
        {
            _sequences.Add(new Sequence(steps, ranges));
        }

        /// <summary>새 패턴만 거리 구간으로 선택하고 현재 단계의 장착 원본을 반환한다.</summary>
        public BossAttackSO PrepareStep(BossAttackRange range, float now)
        {
            if (!HasSequence)
            {
                if (now < _readyAt)
                    return null;

                CollectCandidates(range, false);
                if (_eligible.Count == 0)
                    CollectCandidates(range, true);
                if (_eligible.Count == 0)
                    return null;

                int index = _eligible.Count == 1 ? 0 : Random.Range(0, _eligible.Count);
                _current = _eligible[index];
            }

            return _current.Steps[_stepIndex];
        }

        /// <summary>현재 거리 구간에서 첫 공격이 다른 패턴을 우선하고 대안이 없으면 반복을 허용한다.</summary>
        private void CollectCandidates(BossAttackRange range, bool allowRepeat)
        {
            _eligible.Clear();
            foreach (var sequence in _sequences)
                if ((sequence.Ranges & range) != 0 && (allowRepeat || sequence.Steps[0] != _lastFirstAttack))
                    _eligible.Add(sequence);
        }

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
