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
        public LayerMask ObstacleMask;
        [Tooltip("켜면 위에서만 밟히는 발판에 부딪히지 않고 지나갑니다.")]
        public bool PassesOneWayPlatforms;
        [Tooltip("켜면 부딪힌 뒤의 그림을 날아온 방향으로 돌리지 않습니다.")]
        public bool KeepsImpactUpright;
        [Tooltip("발사될 때 재생합니다. 비워 두면 발사음 없이 날아갑니다.")]
        public SoundCue LaunchSound;
        [Tooltip("대상이나 장애물에 부딪힐 때 재생합니다. 수명이 다해 사라질 때는 재생하지 않습니다.")]
        public SoundCue HitSound;
    }
}
