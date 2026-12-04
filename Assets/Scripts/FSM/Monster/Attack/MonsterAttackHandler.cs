namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>일반 몬스터의 공격 후보 선택·예약과 간격 관리.</summary>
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

        protected void ActivatePreparedAttack()
        {
            ActiveAttack = _pendingAttack;
            _pendingAttack = null;
        }

        // 이전 State 종료 시 재진입용 예약은 유지.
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
