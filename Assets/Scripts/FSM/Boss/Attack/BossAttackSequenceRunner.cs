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
            public readonly float FirstAttackDistance;
            public readonly float Cooldown;
            public float ReadyAt;

            /// <summary>등록할 패턴의 단계 순서, 첫 사거리, 쿨타임을 담는다.</summary>
            public Sequence(BossAttackSO[] steps, float firstAttackDistance, float cooldown)
            {
                Steps = steps;
                FirstAttackDistance = firstAttackDistance;
                Cooldown = cooldown;
            }
        }

        private readonly List<Sequence> _sequences = new();
        private readonly List<Sequence> _eligible = new();
        private readonly float _attackInterval;
        private Sequence _current;
        private int _stepIndex;
        private bool _stepInProgress;
        private bool _leftArena;
        private float _readyAt;

        /// <summary>보스 개체에 적용할 공통 공격 재개 간격을 받는다.</summary>
        public BossAttackSequenceRunner(float attackInterval) => _attackInterval = attackInterval;

        public bool HasSequence => _current != null;

        /// <summary>개체가 선택할 수 있는 패턴을 추가한다.</summary>
        public void Add(BossAttackSO[] steps, float firstAttackDistance, float cooldown) =>
            _sequences.Add(new Sequence(steps, firstAttackDistance, cooldown));

        /// <summary>준비된 패턴이 있고 모두 첫 공격 사거리 밖일 때 접근을 허용한다.</summary>
        public bool CanApproach(float distance, float now)
        {
            if (HasSequence || now < _readyAt)
                return false;

            bool hasReadySequence = false;
            foreach (var sequence in _sequences)
            {
                if (now < sequence.ReadyAt)
                    continue;

                if (distance <= sequence.FirstAttackDistance)
                    return false;

                hasReadySequence = true;
            }

            return hasReadySequence;
        }

        /// <summary>필요하면 패턴을 선택하고 현재 단계의 장착 원본을 반환한다.</summary>
        public BossAttackSO PrepareStep(float distance, float now)
        {
            if (!HasSequence)
            {
                if (now < _readyAt)
                    return null;

                _eligible.Clear();
                foreach (var sequence in _sequences)
                    if (now >= sequence.ReadyAt && distance <= sequence.FirstAttackDistance)
                        _eligible.Add(sequence);

                if (_eligible.Count == 0)
                    return null;

                int index = _eligible.Count == 1 ? 0 : Random.Range(0, _eligible.Count);
                _current = _eligible[index];
            }

            return _current.Steps[_stepIndex];
        }

        /// <summary>예약된 단계의 모션 실행을 시작으로 표시한다.</summary>
        public void BeginStep() => _stepInProgress = true;

        /// <summary>종료 결과에 따라 다음 단계로 넘어가거나 패턴을 마친다.</summary>
        public void EndStep(BossAttackResult result, float finishedAt)
        {
            if (!HasSequence)
                return;

            if (result == BossAttackResult.Running)
            {
                Cancel();
                return;
            }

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

        /// <summary>현재 패턴의 진행 정보만 비워 이미 시작한 쿨타임을 유지한다.</summary>
        public void Cancel()
        {
            _current = null;
            _stepIndex = 0;
            _stepInProgress = false;
            _leftArena = false;
        }

        /// <summary>패턴과 공통 재개 시각을 기록하고 진행 정보를 비운다.</summary>
        private void Finish(float now)
        {
            _current.ReadyAt = now + _current.Cooldown;
            _readyAt = now + _attackInterval;
            Cancel();
        }
    }
}
