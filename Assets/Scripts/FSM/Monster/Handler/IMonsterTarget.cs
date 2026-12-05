namespace ProjectRE
{
    using UnityEngine;

    /// <summary>공용 MonsterController가 사용하는 대상 바인딩과 갱신 계약.</summary>
    internal interface IMonsterTarget
    {
        bool HasValidTarget { get; }
        void BindPlayer(Health health, Collider2D bodyCollider);
        void Refresh();
        void Clear();
    }
}
