namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>보스 공격 전략이 초기화될 때 받는 전투 참조.</summary>
    internal class BossAttackContext
    {
        public Transform Owner { get; }
        public BossEncounter Encounter { get; }

        public BossAttackContext(Transform owner, BossEncounter encounter)
        {
            Owner = owner;
            Encounter = encounter;
        }
    }

    /// <summary>지상 공격에 필요한 부품과 보스별 공중 모션 연결.</summary>
    internal sealed class GroundedBossAttackContext : BossAttackContext
    {
        public GroundedMotor2D Motor { get; }
        public GroundDetector Ground { get; }
        public Collider2D Body { get; }
        public AgentMeleeHitHandler2D HitHandler { get; }
        public Action<bool> SetJumpAirborne { get; }
        public Action OnJumpLanded { get; }
        public AttackRangeIndicator2D RangeIndicator { get; }
        public AttackRangeIndicator2D ProjectilePathIndicator { get; }

        public GroundedBossAttackContext(Transform owner, BossEncounter encounter, GroundedMotor2D motor,
            GroundDetector ground, Collider2D body, AgentMeleeHitHandler2D hitHandler, Action<bool> setJumpAirborne,
            AttackRangeIndicator2D rangeIndicator = null, AttackRangeIndicator2D projectilePathIndicator = null,
            Action onJumpLanded = null)
            : base(owner, encounter)
        {
            Motor = motor;
            Ground = ground;
            Body = body;
            HitHandler = hitHandler;
            SetJumpAirborne = setJumpAirborne;
            OnJumpLanded = onJumpLanded;
            RangeIndicator = rangeIndicator;
            ProjectilePathIndicator = projectilePathIndicator;
        }
    }
}
