namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    [Serializable]
    public sealed class AttackData
    {
        [Tooltip("Animation Event에서 사용하는 타격 순서입니다. 단일 공격은 첫 항목을 사용합니다.")]
        [SerializeField] private AttackHitData[] _hits = new AttackHitData[1];

        public IReadOnlyList<AttackHitData> Hits => _hits;

#if UNITY_EDITOR
        internal const string HitsFieldName = nameof(_hits);
#endif
    }

    [Serializable]
    public struct AttackHitData
    {
        public float damage;
        [Tooltip("공격 원점에서 타격 사각형 중심까지의 오프셋입니다. 근접 공격은 X를 시선에 맞춰 반전하고, 비행 사각형 돌진은 공격 방향으로 회전합니다.")]
        public Vector2 offset;
        [Tooltip("사각형 타격 범위의 전체 가로·세로 길이입니다.")]
        public Vector2 size;
    }
}
