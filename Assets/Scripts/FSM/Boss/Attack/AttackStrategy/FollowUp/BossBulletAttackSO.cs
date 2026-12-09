namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>후속 탄환 공격의 설정을 보관하고 시작 시 보스 체력에 맞는 발사 횟수를 선택한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Follow-Up/Bullet Attack")]
    public sealed class BossBulletAttackSO : BossFollowUpAttackSO
    {
        [Serializable]
        private struct HealthBand
        {
            [Range(0f, 100f)] public float MaxHealthPercent;
            [Min(1)] public int ProjectileCount;
            [Min(1)] public int Repetitions;
        }

        [SerializeField] private BulletVolleySettings _volley = new()
        {
            Damage = 1f,
            ArcHeight = 0.9f,
            SpreadDuration = 0.2f,
            ShotInterval = 0.12f,
            VolleyInterval = 0.2f
        };

        [Tooltip("현재 체력 비율을 포함하는 상한 중 가장 낮은 구간을 사용합니다. 100% 구간을 포함합니다.")]
        [SerializeField] private HealthBand[] _healthBands =
        {
            new() { MaxHealthPercent = 100f, ProjectileCount = 5, Repetitions = 1 }
        };

        /// <summary>보스의 현재 체력 구간에 맞는 발사 수와 반복 횟수를 선택해 후속 탄환 공격을 시작한다.</summary>
        /// <remarks>보스나 Player가 사망하면 남은 준비탄을 거두고 연사를 중단한다.</remarks>
        internal override void Execute(BossAttackContext context, float attackDirection)
        {
            var encounter = context.Encounter;
            if (!encounter.HasLivingPlayer)
                return;

            var health = context.Health;
            var emitter = context.Owner.GetComponent<PooledBulletEmitter2D>();
            double scaledHealth = health.CurrentHealth.Value * 100d;
            float closestLimit = float.PositiveInfinity;
            HealthBand selected = default;

            foreach (var band in _healthBands)
            {
                if (scaledHealth > health.MaxHealth * (double)band.MaxHealthPercent || band.MaxHealthPercent >= closestLimit)
                    continue;

                selected = band;
                closestLimit = band.MaxHealthPercent;
            }

            emitter.Begin(_volley, selected.ProjectileCount, selected.Repetitions,
                () => !health.IsDead.Value && encounter.HasLivingPlayer ? encounter.PlayerPosition : null);
        }
    }
}
