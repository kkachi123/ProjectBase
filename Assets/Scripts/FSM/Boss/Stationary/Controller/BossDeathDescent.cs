namespace ProjectRE
{
    using UniRx;
    using UnityEngine;

    /// <summary>공중에서 쓰러진 보스를 사망 모션 동안 바닥까지 내린다.</summary>
    [RequireComponent(typeof(Health), typeof(BossWarpMotor2D))]
    public sealed class BossDeathDescent : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _speed = 5f;

        private void OnEnable()
        {
            var motor = GetComponent<BossWarpMotor2D>();
            var health = GetComponent<Health>();
            Observable.EveryFixedUpdate().Where(_ => health.IsDead.Value).TakeUntilDisable(this)
                .Subscribe(_ => motor.Descend(_speed));
        }
    }
}
