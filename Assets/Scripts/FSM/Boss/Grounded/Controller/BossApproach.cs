namespace ProjectRE
{
    using UnityEngine;

    /// <summary>패턴 사이에 Player에게 걸어가는 보스의 속도와 걷는 거리. 이 부품이 있는 보스만 걷는다.</summary>
    [DisallowMultipleComponent]
    public sealed class BossApproach : MonoBehaviour
    {
        [SerializeField, Min(0f), Tooltip("걷는 속도입니다. 걷는 모션의 발이 미끄러지지 않는 값에 맞춥니다.")]
        private float _speed = 3f;
        [SerializeField, Min(0f), Tooltip("Player와의 수평 거리가 이 값보다 멀면 걷기 시작합니다. 공격 Handler의 근거리 상한을 넘기지 않습니다.")]
        private float _startDistance = 4.5f;
        [SerializeField, Min(0f), Tooltip("걷다가 수평 거리가 이 값 이하가 되면 멈춥니다. 시작 거리보다 짧게 두어 경계에서 떨지 않게 합니다.")]
        private float _stopDistance = 3.5f;

        internal float Speed => _speed;
        internal float StartDistance => _startDistance;
        internal float StopDistance => _stopDistance;
    }
}
