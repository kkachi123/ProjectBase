namespace ProjectRE
{
    using UnityEngine;

    /// <summary>월드 상태로 판단하는 진행 조건. 새 조건은 구현 클래스를 추가한다.</summary>
    public abstract class ProgressCondition : MonoBehaviour
    {
        public abstract bool IsMet(WorldState world);
    }
}
