namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>보스 공격 패턴의 단계 순서와 최대 시작 거리.</summary>
    [CreateAssetMenu(menuName = "Boss/Attack Sequence")]
    public sealed class BossAttackSequenceSO : ScriptableObject
    {
        [SerializeField] private BossAttackSO[] _steps = Array.Empty<BossAttackSO>();
        [SerializeField, Min(0f), Tooltip("패턴을 시작할 수 있는 최대 수평 거리입니다.")]
        private float _maxDistance;

        internal IReadOnlyList<BossAttackSO> Steps => _steps;
        internal float MaxDistance => _maxDistance;
    }
}
