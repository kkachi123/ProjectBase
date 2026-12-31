namespace ProjectRE
{
    using UnityEngine;

    /// <summary>쏠 때마다 Player의 위치를 기억하고, 여러 발을 벌렸다가 그 자리에 한꺼번에 모이게 쏜다.</summary>
    [CreateAssetMenu(menuName = "Boss/Converging Volley")]
    public sealed class BossConvergingVolleySO : BossVolleySO
    {
        [Header("모이는 길")]
        [SerializeField, Min(2)] private int _count = 5;
        [SerializeField, Min(0f), Tooltip("가장 바깥쪽 탄을 옆으로 당기는 거리입니다. 실제로는 이 거리의 절반쯤 벌어집니다.")]
        private float _spread = 4f;
        [SerializeField, Min(0.1f), Tooltip("쏜 뒤 기억한 자리에 모일 때까지의 시간(초)입니다. 탄환 설정의 속도 대신 씁니다.")]
        private float _travelTime = 1f;

        private Transform _owner;
        private BossEncounter _encounter;

        private protected override void OnInitialize(BossAttackContext context)
        {
            base.OnInitialize(context);
            _owner = context.Owner;
            _encounter = context.Encounter;
        }

        protected override void FireVolley(int volley)
        {
            Vector2 target = _encounter.PlayerPosition;
            Face(target.x - _owner.position.x);
            Vector2 origin = Muzzle;

            // 소리는 기억한 자리로 곧게 가는 가운데 탄만 낸다.
            for (int shot = 0; shot < _count; shot++)
            {
                float side = Mathf.Lerp(-_spread, _spread, (float)shot / (_count - 1));
                Launcher.Launch(new ProjectileCurve(origin, target, side, _travelTime), playSounds: shot == _count / 2);
            }
        }
    }
}
