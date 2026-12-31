namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    /// <summary>공중에서 그로기에 들어가거나 쓰러진 보스를 바닥까지 내린다.</summary>
    [RequireComponent(typeof(BossController), typeof(BossWarpMotor2D))]
    public sealed class BossFloorDescent : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _speed = 5f;

        /// <summary>그로기와 사망 상태인 동안에만 물리 스텝마다 내린다.</summary>
        private void OnEnable()
        {
            var controller = GetComponent<BossController>();
            var motor = GetComponent<BossWarpMotor2D>();
            Observable.FromEvent<Type>(handler => controller.StateChanged += handler,
                    handler => controller.StateChanged -= handler)
                .Select(state => state == typeof(HitState) || state == typeof(DeathState)
                    ? Observable.EveryFixedUpdate()
                    : Observable.Empty<long>())
                .Switch()
                .TakeUntilDisable(this)
                .Subscribe(_ => motor.Descend(_speed));
        }
    }
}
