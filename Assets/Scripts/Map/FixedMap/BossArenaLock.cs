namespace ProjectRE
{
    using UniRx;
    using UnityEngine;

    /// <summary>전투 구역이 잠겨 있는지 정한다. 이어서 싸우는 보스가 있으면 마지막 보스가 쓰러질 때까지 유지한다.</summary>
    public sealed class BossArenaLock : MonoBehaviour
    {
        [SerializeField, Tooltip("이 구역에서 싸우는 순서대로 넣습니다.")]
        private BossEngagement[] _bosses;

        private readonly BoolReactiveProperty _isLocked = new();

        public IReadOnlyReactiveProperty<bool> IsLocked => _isLocked;

        private void OnEnable()
        {
            for (int i = 0; i < _bosses.Length; i++)
            {
                var health = _bosses[i].GetComponent<Health>();
                bool hasNext = i < _bosses.Length - 1;

                // 교전은 보스가 쓰러지거나 Player가 죽으면 끝난다. 다음 보스가 있는 처치만 잠금을 유지한다.
                _bosses[i].IsEngaged.TakeUntilDisable(this)
                    .Subscribe(engaged => _isLocked.Value = engaged || hasNext && health.IsDead.Value);
            }
        }
    }
}
