namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>장착 원본을 개체별로 복제해 실행하는 공격 전략 SO의 공통 타입.</summary>
    /// <remarks>전략의 실행 API와 상태는 Player·몬스터·보스별 파생 타입에 둔다.</remarks>
    public abstract class AgentAttackSO : ScriptableObject
    {
        [SerializeField] private AttackData _data = new();

        public IReadOnlyList<AttackHitData> Hits => _data.Hits;
        protected AttackHitData? FirstHit => Hits.Count > 0 ? Hits[0] : null;

#if UNITY_EDITOR
        public const string HitsPropertyPath = nameof(_data) + "." + AttackData.HitsFieldName;
#endif
    }
}
