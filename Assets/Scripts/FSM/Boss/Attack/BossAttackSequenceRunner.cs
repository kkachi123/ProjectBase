namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>보스 한 개체의 패턴 선택, 진행과 재사용 시각을 관리한다.</summary>
    internal sealed class BossAttackSequenceRunner
    {
        private sealed class Sequence
        {
            public readonly BossAttackSO[] Steps;
            public readonly float MaxDistance;

            /// <summary>패턴의 단계 순서와 최대 시작 거리를 담는다.</summary>
            public Sequence(BossAttackSO[] steps, float maxDistance)
            {
                Steps = steps;
                MaxDistance = maxDistance;
            }
        }

        private readonly List<Sequence> _sequences = new();
        private readonly List<Sequence> _eligible = new();
        private readonly float _attackInterval;
        private Sequence _current;
        private BossAttackSO _lastFirstAttack;
        private int _stepIndex;
        private bool _stepInProgress;
        private bool _leftArena;
        private float _readyAt;

        /// <summary>보스 개체에 적용할 공통 공격 재개 간격을 받는다.</summary>
        public BossAttackSequenceRunner(float attackInterval) => _attackInterval = attackInterval;

        public bool HasRegisteredSequence => _sequences.Count > 0;
        public bool HasSequence => _current != null;

        /// <summary>개체가 선택할 수 있는 패턴을 추가한다.</summary>
        public void Add(BossAttackSO[] steps, float maxDistance) =>
            _sequences.Add(new Sequence(steps, maxDistance));

        /// <summary>공통 회복 후 모든 패턴의 시작 거리 밖일 때만 접근을 허용한다.</summary>
        public bool CanApproach(float distance, float now)
        {
            if (HasSequence || now < _readyAt)
                return false;

            foreach (var sequence in _sequences)
                if (distance <= sequence.MaxDistance)
                    return false;
            return HasRegisteredSequence;
        }

        /// <summary>필요하면 패턴을 선택하고 현재 단계의 장착 원본을 반환한다.</summary>
        public BossAttackSO PrepareStep(float distance, float now)
        {
            if (!HasSequence)
            {
                if (now < _readyAt)
                    return null;

                CollectCandidates(distance, false);
                if (_eligible.Count == 0)
                    CollectCandidates(distance, true);
                if (_eligible.Count == 0)
                    return null;

                int index = _eligible.Count == 1 ? 0 : Random.Range(0, _eligible.Count);
                _current = _eligible[index];
            }

            return _current.Steps[_stepIndex];
        }

        /// <summary>거리 안에서 첫 공격이 다른 패턴을 우선하고 대안이 없으면 반복을 허용한다.</summary>
        private void CollectCandidates(float distance, bool allowRepeat)
        {
            _eligible.Clear();
            foreach (var sequence in _sequences)
                if (distance <= sequence.MaxDistance && (allowRepeat || sequence.Steps[0] != _lastFirstAttack))
                    _eligible.Add(sequence);
        }

        /// <summary>첫 단계가 실제로 시작될 때 다음 선택에 사용할 공격 원본을 기억한다.</summary>
        public void BeginStep()
        {
            _stepInProgress = true;
            if (_stepIndex == 0)
                _lastFirstAttack = _current.Steps[0];
        }

        /// <summary>종료 결과에 따라 다음 단계로 넘어가거나 패턴을 마친다.</summary>
        public void EndStep(BossAttackResult result, float finishedAt)
        {
            if (!HasSequence)
                return;

            _stepInProgress = false;
            _stepIndex++;
            if (result == BossAttackResult.LandingTimedOut || _leftArena || _stepIndex == _current.Steps.Length)
                Finish(finishedAt);
        }

        /// <summary>구역 이탈 시 실행 중인 모션까지 마치고 남은 단계를 종료한다.</summary>
        public void LeaveArena(float now)
        {
            if (_stepInProgress)
                _leftArena = true;
            else
                Finish(now);
        }

        /// <summary>직전 첫 공격과 공통 회복 시각을 유지하고 진행 정보만 비운다.</summary>
        public void Cancel()
        {
            _current = null;
            _stepIndex = 0;
            _stepInProgress = false;
            _leftArena = false;
        }

        /// <summary>공통 회복 종료 시각을 기록하고 패턴을 마친다.</summary>
        private void Finish(float now)
        {
            _readyAt = now + _attackInterval;
            Cancel();
        }
    }
}
