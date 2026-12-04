namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    public abstract class BossCombatSetup : MonoBehaviour
    {
        internal abstract BossCombatRuntime Build(Health health, IAnimationEventSource animationEvents);
        internal virtual Type ResolveEndCue(int cue) => null;
    }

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
