namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>보스 공격 전략이 초기화될 때 받는 전투 참조.</summary>
    internal class BossAttackContext
    {
        public Transform Owner { get; }
        public BossEncounter Encounter { get; }
        public Health Health { get; }
        /// <summary>공격 방향으로 돌아서는 동작. 이동하면서 돌아서거나 아예 돌아서지 않는 보스는 비운다.</summary>
        public Action<float> Face { get; }

        public BossAttackContext(Transform owner, BossEncounter encounter, Health health, Action<float> face = null)
        {
            Owner = owner;
            Encounter = encounter;
            Health = health;
            Face = face;
        }
    }

    /// <summary>지상 공격에 필요한 부품과 보스별 모션 연결.</summary>
    internal sealed class GroundedBossAttackContext : BossAttackContext
    {
        public GroundedMotor2D Motor { get; }
        public GroundDetector Ground { get; }
        public Collider2D Body { get; }
        public AgentMeleeHitHandler2D HitHandler { get; }
        public Action<bool> SetJumpAirborne { get; }
        public Action<bool> SetTravelLanding { get; }
        public Action<int> SetAttackStep { get; }
        public AttackRangeIndicator2D ProjectilePathIndicator { get; }

        // 지상 공격에 필요한 부품과 투사체 경로 표시기를 연결한다.
        public GroundedBossAttackContext(Transform owner, BossEncounter encounter, Health health, GroundedMotor2D motor,
            GroundDetector ground, Collider2D body, AgentMeleeHitHandler2D hitHandler, Action<bool> setJumpAirborne,
            Action<bool> setTravelLanding, Action<int> setAttackStep, AttackRangeIndicator2D projectilePathIndicator)
            : base(owner, encounter, health)
        {
            Motor = motor;
            Ground = ground;
            Body = body;
            HitHandler = hitHandler;
            SetJumpAirborne = setJumpAirborne;
            SetTravelLanding = setTravelLanding;
            SetAttackStep = setAttackStep;
            ProjectilePathIndicator = projectilePathIndicator;
        }
    }
}
