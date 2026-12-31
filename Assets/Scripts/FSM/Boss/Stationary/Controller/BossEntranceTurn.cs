namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    /// <summary>등장 모션이 몸을 가린 동안 Player 쪽으로 돌아선다.</summary>
    [RequireComponent(typeof(BossEngagement), typeof(BossEncounter), typeof(BossWarpMotor2D))]
    public sealed class BossEntranceTurn : MonoBehaviour
    {
        [SerializeField, Min(0f), Tooltip("등장 모션을 시작한 뒤 돌아설 때까지의 시간(초)입니다. 몸이 다 가려진 장에 맞춥니다.")]
        private float _turnTime = 1.02f;

        private void OnEnable() =>
            GetComponent<BossEngagement>().IsEntering.Where(entering => entering)
                .SelectMany(_ => Observable.Timer(TimeSpan.FromSeconds(_turnTime))).TakeUntilDisable(this).Subscribe(_ => Turn());

        private void Turn() =>
            GetComponent<BossWarpMotor2D>().Face(GetComponent<BossEncounter>().PlayerPosition.x - transform.position.x);
    }
}
