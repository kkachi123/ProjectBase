namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>장착 공격의 후보 선택과 공격별 회복·쿨타임 관리.</summary>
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

        internal bool HasReadyAttack(float now)
        {
            foreach (var attack in _attacks)
                if (now >= attack.ReadyAt)
                    return true;

            return false;
        }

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
            _completed = _active.Attack.IsComplete ? _active : null;
            _active.Attack.End();
            _active = null;
        }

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
