namespace ProjectRE
{
    using UnityEngine;

    /// <summary>직선 투사체 설정.</summary>
    [CreateAssetMenu(fileName = "ProjectileData", menuName = "ProjectRE/Projectile Data")]
    public class ProjectileDataSO : ScriptableObject
    {
        public AgentProjectile2D Prefab;
        public float Speed = 6f;
        public float Lifetime = 3f;
        public float Radius = 0.08f;
        public LayerMask ObstacleMask;
    }
}
