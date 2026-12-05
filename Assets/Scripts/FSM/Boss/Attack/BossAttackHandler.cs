namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>보스 공격을 예약·실행·완료 단계로 관리하고 회복 진입 시 슬롯별 쿨타임을 시작한다.</summary>
    public abstract class BossAttackHandler : AgentAttackHandler
    {
        private sealed class EquippedAttack
        {
            public readonly int AnimatorAttackType;
            public readonly BossAttackSO Attack;
            public float ReadyAt;

            public EquippedAttack(int animatorAttackType, BossAttackSO attack)
            {
                AnimatorAttackType = animatorAttackType;
                Attack = attack;
            }
        }

        private readonly List<EquippedAttack> _attacks = new();
        private readonly List<EquippedAttack> _eligible = new();
        private ICombatAnimation _animation;
        private EquippedAttack _prepared;
        private EquippedAttack _active;
        private EquippedAttack _completed;
        private float _direction;

        internal bool IsComplete => _active.Attack.IsComplete;

        protected void Initialize(ICombatAnimation animation) => _animation = animation;

        protected T EquipAttack<T>(T source, int animationType) where T : BossAttackSO
        {
            T attack = CreateRuntimeAttack(source);
            _attacks.Add(new EquippedAttack(animationType, attack));
            return attack;
        }

#if UNITY_EDITOR
        protected BossAttackSO GetRuntimeAttack(int index) => index < _attacks.Count ? _attacks[index].Attack : null;
#endif

        /// <summary>사거리와 무관하게 쿨타임이 끝난 공격이 있는지 접근 State에서 확인한다.</summary>
        internal bool HasReadyAttack(float now)
        {
            foreach (var attack in _attacks)
                if (now >= attack.ReadyAt)
                    return true;

            return false;
        }

        /// <summary>사거리와 슬롯별 쿨타임을 충족한 공격 중 하나를 전이 시점에 예약한다.</summary>
        internal bool TryPrepareAttack(float distance, float direction, float now)
        {
            _eligible.Clear();
            foreach (var candidate in _attacks)
                if (now >= candidate.ReadyAt && distance <= candidate.Attack.MaxDistance)
                    _eligible.Add(candidate);

            if (_eligible.Count == 0)
                return false;

            int index = _eligible.Count == 1 ? 0 : Random.Range(0, _eligible.Count);
            _prepared = _eligible[index];
            _direction = direction;
            return true;
        }

        internal void BeginAttack()
        {
            _active = _prepared;
            _prepared = null;
            _completed = null;
            _animation.SetAttackType(_active.AnimatorAttackType);
            _active.Attack.Begin(_direction);
        }

        internal void FixedExecute(float deltaTime) => _active.Attack.FixedExecute(deltaTime);
        internal void OnFrame(int cue) => _active.Attack.OnFrame(cue);

        internal void EndAttack()
        {
            // 정상 완료 정보는 Attack.Exit 이후 Recovery.Enter에 전달한다.
            _completed = _active.Attack.IsComplete ? _active : null;
            _active.Attack.End();
            _active = null;
        }

        /// <summary>직전 완료 공격의 회복 모션·시간을 반환하고 해당 슬롯의 쿨타임을 설정한다.</summary>
        internal (int AttackType, float Duration) BeginRecovery(float now)
        {
            var completed = _completed;
            _completed = null;
            completed.ReadyAt = now + completed.Attack.Cooldown;
            return (completed.AnimatorAttackType, completed.Attack.RecoveryDuration);
        }

        protected override void ClearRuntimeReferences()
        {
            _attacks.Clear();
            _eligible.Clear();
            _prepared = null;
            _active = null;
            _completed = null;
            _animation = null;
        }
    }
}
