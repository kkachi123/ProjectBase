namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>거리와 쿨타임으로 몬스터의 공격 후보를 선택한다.</summary>
    public abstract class MonsterAttackHandler<TAttack> : EnemyAttackHandler<TAttack> where TAttack : MonsterAttackSO
    {
        protected sealed class AttackCooldown
        {
            public float ReadyAt { get; set; }
        }

        private readonly List<(EquippedAttack Slot, AttackCooldown Cooldown)> _attacks = new();
        private readonly List<EquippedAttack> _eligible = new();

        /// <summary>장착 공격을 자동 선택 후보에 등록한다. 같은 쿨타임 객체를 쓰는 후보는 사용 가능 시각을 공유한다.</summary>
        protected TAttack RegisterSelectableAttack(TAttack source, int animatorAttackType, AttackCooldown cooldown)
        {
            var slot = RegisterAttackSlot(source, animatorAttackType);
            _attacks.Add((slot, cooldown));
            return slot.Attack;
        }

        /// <summary>장착 공격 중 현재 거리에 닿는 공격이 있는지 확인한다.</summary>
        protected bool HasAttackInRange(float distance)
        {
            foreach (var candidate in _attacks)
                if (distance <= candidate.Slot.Attack.MaxAttackDistance)
                    return true;
            return false;
        }

        /// <summary>사거리와 쿨타임을 충족한 공격 중 하나를 전이 시점에 예약한다.</summary>
        protected bool TryPrepareAttack(float distance, float now)
        {
            _eligible.Clear();
            foreach (var candidate in _attacks)
                if (now >= candidate.Cooldown.ReadyAt && distance <= candidate.Slot.Attack.MaxAttackDistance)
                    _eligible.Add(candidate.Slot);

            if (_eligible.Count == 0)
                return false;

            int index = _eligible.Count == 1 ? 0 : Random.Range(0, _eligible.Count);
            PrepareAttack(_eligible[index]);
            return true;
        }

        /// <summary>같은 간격을 쓰는 공격의 다음 사용 가능 시각을 기록한다.</summary>
        protected static void StartCooldown(AttackCooldown cooldown, float interval, float now) =>
            cooldown.ReadyAt = now + interval;

        /// <summary>공통 실행 참조와 자동 선택 후보를 비운다.</summary>
        protected override void ClearRuntimeReferences()
        {
            base.ClearRuntimeReferences();
            _attacks.Clear();
            _eligible.Clear();
        }
    }
}
