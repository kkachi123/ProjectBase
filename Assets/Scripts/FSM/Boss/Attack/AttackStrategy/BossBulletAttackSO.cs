namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>후속 탄환 공격의 설정을 보관하고 시작 시 보스 체력에 맞는 발사 횟수를 선택한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Follow-Up/Bullet Attack")]
    public sealed class BossBulletAttackSO : ScriptableObject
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
        /// <param name="owner">체력과 탄환 발사기를 조회할 보스 루트.</param>
        /// <param name="encounter">연사 중 Player의 생존 여부와 최신 위치를 조회할 전투 구역 정보.</param>
        internal void Execute(Transform owner, BossEncounter encounter)
        {
            if (!owner.TryGetComponent<PooledBulletEmitter2D>(out var emitter))
                return;

            var health = owner.GetComponent<Health>();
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

            if (selected.Repetitions > 0)
                emitter.Begin(_volley, selected.ProjectileCount, selected.Repetitions,
                    () => encounter.HasLivingPlayer ? encounter.PlayerPosition : null);
        }
    }
}
