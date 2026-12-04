namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>개체별 공격 SO 복제본의 생성과 해제.</summary>
    public abstract class AgentAttackHandler : MonoBehaviour
    {
        private readonly List<AgentAttackSO> _runtimeAttacks = new();

        protected T CreateRuntimeAttack<T>(T source) where T : AgentAttackSO
        {
            T attack = Instantiate(source);
            attack.name = source.name + " (Runtime)";
            attack.hideFlags = HideFlags.DontSave;
            _runtimeAttacks.Add(attack);
            return attack;
        }

        /// <summary>현재 State 종료 후 실행 참조와 복제본 해제.</summary>
        public void Dispose()
        {
            ClearRuntimeReferences();
            foreach (AgentAttackSO attack in _runtimeAttacks)
                Destroy(attack);
            _runtimeAttacks.Clear();
        }

        protected abstract void ClearRuntimeReferences();
    }
}
