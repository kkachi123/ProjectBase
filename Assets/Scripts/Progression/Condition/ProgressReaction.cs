namespace ProjectRE
{
    using UnityEngine;

    /// <summary>맵이 시작될 때와 월드 상태가 바뀔 때 조건 결과를 구현 클래스에 넘긴다.</summary>
    public abstract class ProgressReaction : MonoBehaviour
    {
        [SerializeField] private ProgressCondition _condition;

        private WorldState _world;

        private void Start()
        {
            // 맵 Scene을 Run 없이 그대로 Play하면 Managers가 없다.
            if (Managers.Instance == null) return;

            _world = Managers.Instance.World;
            _world.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_world == null) return;

            _world.Changed -= Refresh;
        }

        private void Refresh() => Apply(_condition.IsMet(_world));

        /// <summary>조건 결과를 반영한다. 결과가 그대로여도 다시 불릴 수 있다.</summary>
        protected abstract void Apply(bool isMet);
    }
}
