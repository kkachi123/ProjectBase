namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>패턴을 선택할 수 있는 전투 페이즈.</summary>
    [Flags]
    public enum BossPhase
    {
        First = 1,
        Second = 2,
        All = First | Second
    }

    /// <summary>보스 공격 패턴의 단계 순서와 시작 가능한 거리 구간.</summary>
    [CreateAssetMenu(menuName = "Boss/Attack Sequence")]
    public sealed class BossAttackSequenceSO : ScriptableObject
    {
        [SerializeField] private BossAttackSO[] _steps = Array.Empty<BossAttackSO>();
        [SerializeField, Tooltip("패턴을 시작할 수 있는 수평 거리 구간입니다.")]
        private BossAttackRange _ranges;
        [SerializeField] private BossPhase _phases = BossPhase.All;

        internal IReadOnlyList<BossAttackSO> Steps => _steps;
        internal BossPhase Phases => _phases;
        internal BossAttackRange Ranges => _ranges;
    }
}
