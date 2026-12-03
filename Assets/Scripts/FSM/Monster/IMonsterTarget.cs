namespace ProjectRE
{
    using UnityEngine;

    internal interface IMonsterTarget
    {
        bool HasValidTarget { get; }
        void BindPlayer(Health health, Collider2D bodyCollider);
        void Refresh();
        void Clear();
    }
}
