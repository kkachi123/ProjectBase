namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>데몬 슬라임의 장착 SO·모션 타입을 보관하고 복제본에 전용 부품을 주입한다.</summary>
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

        IEnumerable<(AgentAttackSO Asset, string Label)> IAttackLoadoutSource.GetEquippedAttacks()
        {
            foreach (AttackDefinition definition in _attackDefinitions)
                if (definition.Attack != null)
                    yield return (definition.Attack, definition.Attack.name);
        }

#if UNITY_EDITOR
        /// <summary>거리 Gizmo는 실행 중 복제본의 거리, 편집 중 원본의 거리를 표시한다.</summary>
        public IEnumerable<(string Label, float MaxDistance)> GetAttackRanges()
        {
            for (int i = 0; i < _attackDefinitions.Length; i++)
            {
                var asset = _attackDefinitions[i].Attack;
                if (asset == null)
                    continue;

                var attack = Application.isPlaying ? GetRuntimeAttack(i) ?? asset : asset;
                yield return (asset.name, attack.MaxAttackDistance);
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
