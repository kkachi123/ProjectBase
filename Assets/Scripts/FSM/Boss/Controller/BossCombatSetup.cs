namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>보스별 부품과 Factory를 조립해 공용 BossController에 실행 구성을 제공한다.</summary>
    public abstract class BossCombatSetup : MonoBehaviour
    {
        [Header("그로기")]
        [SerializeField, Range(0f, 100f), InspectorName("Health Threshold Percent")]
        private float _staggerHealthPercent = 50f;
        [SerializeField, Min(0.1f)] private float _staggerDuration = 1f;

        protected float StaggerHealthPercent => _staggerHealthPercent;
        protected float StaggerDuration => _staggerDuration;

        /// <summary>최초 시작 시 State 목록·시작 타입·전투 의존성을 구성한다.</summary>
        internal abstract BossCombatRuntime Build(Health health, IAnimationEventSource animationEvents);
    }

    /// <summary>Controller가 시작·물리 갱신·정리에 재사용하는 개체별 전투 구성.</summary>
    internal sealed class BossCombatRuntime
    {
        public Dictionary<Type, AgentStateBase> States { get; set; }
        public Type InitialState { get; set; }
        public BossEncounter Encounter { get; set; }
        public BossEngagement Engagement { get; set; }
        public IDeathAnimation DeathAnimation { get; set; }
        public IAgentMovementStop MovementStop { get; set; }
        public BossAttackHandler Attack { get; set; }
        public Action RefreshSensors { get; set; }
    }
}
