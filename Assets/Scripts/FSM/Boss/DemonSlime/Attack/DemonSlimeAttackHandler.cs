namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    [Serializable]
    public sealed class DemonSlimeAttackHandler
    {
        [Serializable]
        private struct AttackDefinition
        {
            public int AnimatorAttackType;
            public DemonSlimeAttackSO Attack;
        }

        [SerializeField] private AttackDefinition[] _attackDefinitions = Array.Empty<AttackDefinition>();

        private readonly List<AttackDefinition> _strategies = new();
        private DemonSlimeAttackContext _context;
        private AttackDefinition _prepared;
        private AttackDefinition _active;
        private float _targetX;
        private float _direction;

        internal bool IsComplete => _active.Attack.IsComplete;
        internal int RecoveryType { get; private set; }
        internal float RecoveryDuration { get; private set; }

        // 장착된 공격 원본 조회.
        internal IEnumerable<(ScriptableObject Asset, string Label)> GetEquippedAttacks()
        {
            foreach (AttackDefinition definition in _attackDefinitions)
                if (definition.Attack != null)
                    yield return (definition.Attack, definition.Attack.name);
        }

        /// <summary>장착 SO마다 개체별 실행 복제본 생성.</summary>
        internal void Initialize(DemonSlimeAttackContext context)
        {
            _context = context;
            foreach (var definition in _attackDefinitions)
            {
                var strategy = UnityEngine.Object.Instantiate(definition.Attack);
                strategy.hideFlags = HideFlags.DontSave;
                strategy.Initialize(context);
                _strategies.Add(new AttackDefinition { AnimatorAttackType = definition.AnimatorAttackType, Attack = strategy });
            }
        }

        /// <summary>거리 조건을 만족하는 공격 중 최대 거리가 가장 짧은 공격 선택.</summary>
        internal bool TryPrepareAttack(float targetX)
        {
            float deltaX = targetX - _context.Owner.position.x;
            float distance = Mathf.Abs(deltaX);
            float nearestRange = float.PositiveInfinity;
            _prepared = default;
            foreach (var candidate in _strategies)
            {
                if (distance <= candidate.Attack.MaxDistance && candidate.Attack.MaxDistance < nearestRange)
                {
                    _prepared = candidate;
                    nearestRange = candidate.Attack.MaxDistance;
                }
            }

            if (_prepared.Attack == null)
                return false;

            _targetX = targetX;
            _direction = deltaX == 0f ? Mathf.Sign(_context.Owner.localScale.x) : Mathf.Sign(deltaX);
            return true;
        }

        internal void BeginAttack()
        {
            _active = _prepared;
            _prepared = default;
            _context.Animator.SetAttackType(_active.AnimatorAttackType);
            _active.Attack.Begin(_targetX, _direction);
        }

        internal void FixedExecute(float deltaTime) => _active.Attack.FixedExecute(deltaTime);
        internal void OnFrame(DemonSlimeAnimationCue cue) => _active.Attack.OnFrame(cue);

        /// <summary>완료된 공격의 회복 설정을 넘기고 현재 실행 정리.</summary>
        internal void EndAttack()
        {
            RecoveryType = _active.Attack.IsComplete ? _active.AnimatorAttackType : 0;
            RecoveryDuration = _active.Attack.IsComplete ? _active.Attack.RecoveryDuration : 0f;
            _active.Attack.End();
            _active = default;
        }

        internal void Dispose()
        {
            foreach (var strategy in _strategies)
                UnityEngine.Object.Destroy(strategy.Attack);
            _strategies.Clear();
        }
    }
}
