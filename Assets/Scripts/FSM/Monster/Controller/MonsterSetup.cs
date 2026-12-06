namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>이동 방식에 맞는 부품과 State를 조립하고 물리 실행 시점을 연결한다.</summary>
    [DisallowMultipleComponent]
    public abstract class MonsterSetup : MonoBehaviour
    {
        internal abstract void Prepare();
        internal abstract MonsterRuntime Build(Health health, IAnimationEventSource animationEvents);
        internal abstract void FixedTick(AgentStateBase state, bool isDead);
        internal virtual void AfterStateUpdate(AgentStateBase state, bool isDead) { }
        internal virtual void ClearPendingMotion() { }
    }

    internal sealed class MonsterRuntime
    {
        internal Dictionary<Type, AgentStateBase> States { get; set; }
        internal IMonsterTarget Target { get; set; }
        internal IAgentMovementStop Movement { get; set; }
        internal AgentAttackHandler Attack { get; set; }
        internal Type PatrolWaitState { get; set; }
        internal Type ChaseState { get; set; }
    }
}
