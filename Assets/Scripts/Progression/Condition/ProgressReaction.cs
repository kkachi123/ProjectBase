namespace ProjectRE
{
    using UnityEngine;

    /// <summary>맵이 시작될 때와 월드 상태가 바뀔 때 조건 결과를 구현 클래스에 넘긴다.</summary>
    public abstract class ProgressReaction : MonoBehaviour
    {
        [SerializeField] private ProgressCondition _condition;

        private void Start()
        {
            Managers.Instance.World.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            Managers.Instance.World.Changed -= Refresh;
        }

        private void Refresh() => Apply(_condition.IsMet(Managers.Instance.World));

        /// <summary>조건 결과를 반영한다. 결과가 그대로여도 다시 불릴 수 있다.</summary>
        protected abstract void Apply(bool isMet);
    }
}
