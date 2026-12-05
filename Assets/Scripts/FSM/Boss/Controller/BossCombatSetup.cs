namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>보스별 부품과 Factory를 조립해 공용 BossController에 실행 구성을 제공한다.</summary>
    public abstract class BossCombatSetup : MonoBehaviour
    {
        /// <summary>최초 시작 시 State 목록·시작 타입·전투 의존성을 구성한다.</summary>
        internal abstract BossCombatRuntime Build(Health health, IAnimationEventSource animationEvents);
        /// <summary>보스별 피격·사망 종료 Cue를 해당 State 타입으로 해석한다.</summary>
        internal virtual Type ResolveEndCue(int cue) => null;
    }

    /// <summary>Controller가 시작·물리 갱신·정리에 재사용하는 개체별 전투 구성.</summary>
    internal sealed class BossCombatRuntime
    {
        public Dictionary<Type, AgentStateBase> States { get; set; }
        public Type InitialState { get; set; }
        public BossEncounter Encounter { get; set; }
        public IDeathAnimation DeathAnimation { get; set; }
        public IAgentMovementStop MovementStop { get; set; }
        public BossAttackHandler Attack { get; set; }
        public Action RefreshSensors { get; set; }
    }
}
