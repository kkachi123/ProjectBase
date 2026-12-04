namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    [DisallowMultipleComponent]
    public sealed class DemonSlimeAttackHandler : BossAttackHandler, IAttackLoadoutSource
    {
        [Serializable]
        private struct AttackDefinition
        {
            public int AnimatorAttackType;
            public DemonSlimeAttackSO Attack;
        }

        [SerializeField] private AttackDefinition[] _attackDefinitions = Array.Empty<AttackDefinition>();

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

                var attack = Application.isPlaying ? GetRuntimeAttack(i) ?? asset : asset;
                yield return (asset.name, attack.MaxDistance);
            }
        }
#endif

        internal void Initialize(DemonSlimeAttackContext context)
        {
            base.Initialize(context.Animator);
            foreach (var definition in _attackDefinitions)
                EquipAttack(definition.Attack, definition.AnimatorAttackType).Initialize(context);
        }
    }
}
