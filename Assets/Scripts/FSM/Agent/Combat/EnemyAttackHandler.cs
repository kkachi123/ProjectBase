namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>일반 몬스터와 보스의 공격 등록·선택·예약 및 실행 전달을 관리한다.</summary>
    public abstract class EnemyAttackHandler<TAttack> : AgentAttackHandler where TAttack : EnemyAttackSO
    {
        protected sealed class AttackCooldown
        {
            public float ReadyAt { get; set; }
        }

        protected sealed class EquippedAttack
        {
            public TAttack Attack { get; }
            public int AnimatorAttackType { get; }
            public AttackCooldown Cooldown { get; }

            public EquippedAttack(TAttack attack, int animatorAttackType, AttackCooldown cooldown)
            {
                Attack = attack;
                AnimatorAttackType = animatorAttackType;
                Cooldown = cooldown;
            }
        }

        private readonly List<EquippedAttack> _attacks = new();
        private readonly List<EquippedAttack> _eligible = new();
        private EquippedAttack _prepared;
        private EquippedAttack _active;

        protected TAttack ActiveAttack => _active.Attack;

        /// <summary>장착 항목마다 실행 SO를 복제한다. 같은 쿨타임 객체를 받는 항목들은 사용 가능 시각을 공유한다.</summary>
        protected TAttack RegisterAttack(TAttack source, int animatorAttackType, AttackCooldown cooldown) =>
            RegisterSlot(source, animatorAttackType, cooldown).Attack;

        /// <summary>별도 선택 정책을 쓰는 장착 슬롯도 공용 실행 수명을 사용한다.</summary>
        protected EquippedAttack RegisterSlot(TAttack source, int animatorAttackType, AttackCooldown cooldown = null)
        {
            var slot = new EquippedAttack(CreateRuntimeAttack(source), animatorAttackType, cooldown);
            if (cooldown != null)
                _attacks.Add(slot);
            return slot;
        }

        protected bool HasAttackInRange(float distance)
        {
            foreach (var attack in _attacks)
                if (distance <= attack.Attack.MaxAttackDistance)
                    return true;
            return false;
        }

        /// <summary>사거리와 쿨타임을 충족한 공격 중 하나를 전이 시점에 예약한다.</summary>
        protected bool TryPrepareAttack(float distance, float now)
        {
            _eligible.Clear();
            foreach (var candidate in _attacks)
                if (now >= candidate.Cooldown.ReadyAt && distance <= candidate.Attack.MaxAttackDistance)
                    _eligible.Add(candidate);

            if (_eligible.Count == 0)
                return false;

            int index = _eligible.Count == 1 ? 0 : Random.Range(0, _eligible.Count);
            PrepareAttack(_eligible[index]);
            return true;
        }

        /// <summary>다음 Attack State가 시작할 슬롯을 예약한다.</summary>
        protected void PrepareAttack(EquippedAttack attack) => _prepared = attack;
        /// <summary>아직 시작하지 않은 공격 예약을 비운다.</summary>
        protected void ClearPreparedAttack() => _prepared = null;

        /// <summary>이전 State가 종료된 뒤 새 Attack State 진입 시 예약한 전략을 실행으로 옮긴다.</summary>
        public void BeginAttack()
        {
            _active = _prepared;
            _prepared = null;
            OnBeginAttack(_active);
        }

        protected abstract void OnBeginAttack(EquippedAttack attack);

        public void Execute(float deltaTime) => ActiveAttack.Execute(deltaTime);
        public void FixedExecute(float deltaTime) => ActiveAttack.FixedExecute(deltaTime);
        public void OnFrame(int parameter) => ActiveAttack.OnFrame(parameter);
        public virtual void OnAnimationEnd() => ActiveAttack.OnAnimationEnd();

        /// <summary>현재 실행만 정리한다. Attack → Attack 전이에서 먼저 잡은 예약을 유지한다.</summary>
        public void EndAttack()
        {
            OnEndAttack(_active);
            ActiveAttack.End();
            _active = null;
        }

        protected virtual void OnEndAttack(EquippedAttack attack) { }

        protected static void StartCooldown(AttackCooldown cooldown, float interval, float now) =>
            cooldown.ReadyAt = now + interval;

        protected override void ClearRuntimeReferences()
        {
            _attacks.Clear();
            _eligible.Clear();
            _prepared = null;
            _active = null;
        }
    }
}
