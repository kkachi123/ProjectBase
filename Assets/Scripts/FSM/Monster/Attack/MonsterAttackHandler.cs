namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>일반 몬스터가 공유하는 사거리 후보 선택·예약과 개체별 공격 간격.</summary>
    /// <remarks>거리 계산과 간격을 시작하는 시점은 지상·비행의 구현에서 정한다.</remarks>
    public abstract class MonsterAttackHandler<TAttack> : AgentAttackHandler where TAttack : AgentAttackSO
    {
        private readonly List<TAttack> _attacks = new();
        private readonly List<TAttack> _eligible = new();
        private TAttack _pendingAttack;
        private float _nextAttackTime;

        protected TAttack ActiveAttack { get; private set; }

        protected abstract bool TryGetTargetDistance(out float distance);
        protected abstract float GetAttackDistance(TAttack attack);

        protected void RegisterAttack(TAttack attack) => _attacks.Add(attack);

        protected bool HasAttackInRange(float distance)
        {
            foreach (TAttack attack in _attacks)
                if (distance <= GetAttackDistance(attack))
                    return true;
            return false;
        }

        /// <summary>Attack 전이 조건에서 사거리 안 후보를 균등하게 골라 다음 전략을 예약한다.</summary>
        public bool TryPrepareAttack()
        {
            if (Time.time < _nextAttackTime || !TryGetTargetDistance(out float distance))
                return false;

            _eligible.Clear();
            foreach (TAttack attack in _attacks)
                if (distance <= GetAttackDistance(attack))
                    _eligible.Add(attack);

            if (_eligible.Count == 0)
                return false;

            _pendingAttack = _eligible[Random.Range(0, _eligible.Count)];
            return true;
        }

        /// <summary>이전 State가 종료된 뒤 새 Attack State 진입 시 예약한 전략을 실행으로 옮긴다.</summary>
        protected void ActivatePreparedAttack()
        {
            ActiveAttack = _pendingAttack;
            _pendingAttack = null;
        }

        // Attack에서 다시 Attack으로 전이할 때 다음 예약은 유지한다.
        protected void ClearActiveAttack() => ActiveAttack = null;

        protected void StartCooldown(float interval) => _nextAttackTime = Time.time + interval;

        protected override void ClearRuntimeReferences()
        {
            _attacks.Clear();
            _eligible.Clear();
            _pendingAttack = null;
            ClearActiveAttack();
        }
    }
}
