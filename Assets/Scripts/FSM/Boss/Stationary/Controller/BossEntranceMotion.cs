namespace ProjectRE
{
    using UniRx;
    using UnityEngine;

    /// <summary>교전이 시작되면 등장 모션을 켜고, 대기 모션에 이를 때까지 피해를 막는다.</summary>
    [RequireComponent(typeof(BossEngagement), typeof(StationaryBossAnimator), typeof(Health))]
    public sealed class BossEntranceMotion : MonoBehaviour
    {
        private StationaryBossAnimator _animator;
        private Health _health;

        private void Awake()
        {
            _animator = GetComponent<StationaryBossAnimator>();
            _health = GetComponent<Health>();
        }

        // 다시 켜지면 Animator도 등장 전 모습으로 돌아가므로 매번 새로 시작한다.
        private void OnEnable()
        {
            _health.IsInvulnerable = true;
            GetComponent<BossEngagement>().IsEngaged.Where(engaged => engaged).Take(1).TakeUntilDisable(this)
                .Subscribe(_ => Begin());
        }

        private void Begin()
        {
            _animator.SetEntered(true);
            Observable.EveryUpdate().Where(_ => _animator.CanStartAttack).Take(1).TakeUntilDisable(this)
                .Subscribe(_ => _health.IsInvulnerable = false);
        }
    }
}
