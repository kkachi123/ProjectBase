namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    [DisallowMultipleComponent]
    public sealed class DemonSlimeAttackHandler : MonoBehaviour, IAttackLoadoutSource
    {
        [Serializable]
        private struct AttackDefinition
        {
            public int AnimatorAttackType;
            public DemonSlimeAttackSO Attack;
        }

        private sealed class EquippedAttack
        {
            public readonly int AnimatorAttackType;
            public readonly DemonSlimeAttackSO Attack;
            public float ReadyAt;

            public EquippedAttack(int animatorAttackType, DemonSlimeAttackSO attack)
            {
                AnimatorAttackType = animatorAttackType;
                Attack = attack;
            }
        }

        [SerializeField] private AttackDefinition[] _attackDefinitions = Array.Empty<AttackDefinition>();

        private readonly List<EquippedAttack> _strategies = new();
        private readonly List<EquippedAttack> _eligible = new();
        private DemonSlimeAttackContext _context;
        private EquippedAttack _prepared;
        private EquippedAttack _active;
        private EquippedAttack _completed;
        private float _direction;

        internal bool IsComplete => _active.Attack.IsComplete;

        // 장착된 공격 원본 조회.
        IEnumerable<(ScriptableObject Asset, string Label)> IAttackLoadoutSource.GetEquippedAttacks()
        {
            foreach (AttackDefinition definition in _attackDefinitions)
                if (definition.Attack != null)
                    yield return (definition.Attack, definition.Attack.name);
        }

#if UNITY_EDITOR
        public IEnumerable<(string Label, float MaxDistance)> GetAttackRanges()
        {
            for (int i = 0; i < _attackDefinitions.Length; i++)
            {
                var asset = _attackDefinitions[i].Attack;
                if (asset == null)
                    continue;

                var attack = Application.isPlaying && i < _strategies.Count ? _strategies[i].Attack : asset;
                yield return (asset.name, attack.MaxDistance);
            }
        }
#endif

        /// <summary>장착 SO마다 개체별 실행 복제본 생성.</summary>
        internal void Initialize(DemonSlimeAttackContext context)
        {
            _context = context;
            foreach (var definition in _attackDefinitions)
            {
                var strategy = UnityEngine.Object.Instantiate(definition.Attack);
                strategy.hideFlags = HideFlags.DontSave;
                strategy.Initialize(context);
                _strategies.Add(new EquippedAttack(definition.AnimatorAttackType, strategy));
            }
        }

        internal bool HasReadyAttack(float now)
        {
            foreach (var attack in _strategies)
                if (now >= attack.ReadyAt)
                    return true;

            return false;
        }

        /// <summary>현재 발동 가능한 공격만 추첨.</summary>
        internal bool TryPrepareAttack(float targetX, float now)
        {
            if (!_context.Ground.IsGrounded)
                return false;

            float deltaX = targetX - _context.Owner.position.x;
            float distance = Mathf.Abs(deltaX);

            _eligible.Clear();
            foreach (var candidate in _strategies)
                if (now >= candidate.ReadyAt && distance <= candidate.Attack.MaxDistance)
                    _eligible.Add(candidate);

            if (_eligible.Count == 0)
                return false;

            int index = _eligible.Count == 1 ? 0 : UnityEngine.Random.Range(0, _eligible.Count);
            _prepared = _eligible[index];
            _direction = deltaX == 0f ? Mathf.Sign(_context.Owner.localScale.x) : Mathf.Sign(deltaX);
            return true;
        }

        internal void BeginAttack()
        {
            _active = _prepared;
            _prepared = null;
            _completed = null;
            _context.Animator.SetAttackType(_active.AnimatorAttackType);
            _active.Attack.Begin(_direction);
        }

        internal void FixedExecute(float deltaTime) => _active.Attack.FixedExecute(deltaTime);
        internal void OnFrame(DemonSlimeAnimationCue cue) => _active.Attack.OnFrame(cue);

        /// <summary>완료된 공격의 회복 설정을 넘기고 현재 실행 정리.</summary>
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

        internal void Dispose()
        {
            foreach (var strategy in _strategies)
                UnityEngine.Object.Destroy(strategy.Attack);
            _strategies.Clear();
            _eligible.Clear();
        }
    }
}
