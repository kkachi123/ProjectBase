namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>공격 SO의 개체별 실행 복제본을 생성·해제하는 공용 기반.</summary>
    /// <remarks>파생 Handler는 장착 원본을 보관하고 공격 선택·비용·간격을 결정한다.</remarks>
    public abstract class AgentAttackHandler : MonoBehaviour
    {
        private readonly List<AgentAttackSO> _runtimeAttacks = new();

        /// <summary>장착 항목을 초기화할 때 원본 SO를 씬에 저장되지 않는 실행본으로 복제한다.</summary>
        protected T CreateRuntimeAttack<T>(T source) where T : AgentAttackSO
        {
            T attack = Instantiate(source);
            attack.name = source.name + " (Runtime)";
            attack.hideFlags = HideFlags.DontSave;
            _runtimeAttacks.Add(attack);
            return attack;
        }

        /// <summary>Controller가 개체 파괴 과정에서 현재 State를 종료한 뒤 호출한다.</summary>
        public void Dispose()
        {
            ClearRuntimeReferences();
            foreach (AgentAttackSO attack in _runtimeAttacks)
                Destroy(attack);
            _runtimeAttacks.Clear();
        }

        /// <summary>복제본을 파괴하기 전에 파생 Handler의 전략·예약·실행 참조를 비운다.</summary>
        protected abstract void ClearRuntimeReferences();
    }
}
