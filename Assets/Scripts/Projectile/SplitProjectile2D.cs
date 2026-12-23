namespace ProjectRE
{
    using UnityEngine;

    /// <summary>던진 손에서 출발해 배정된 경로까지 벌어진 뒤 직진하는 투사체.</summary>
    public sealed class SplitProjectile2D : AgentProjectile2D
    {
        [SerializeField, Tooltip("벌어지는 동안 꺼 두고 직진할 때 켜는 판정입니다.")]
        private Collider2D _hitBox;
        [SerializeField, Tooltip("발사한 Agent의 원점에서 던지는 손까지의 앞쪽 거리와 높이입니다.")]
        private Vector2 _handOffset = new(3.8f, 3.5f);
        [SerializeField, Min(0f), Tooltip("손을 떠난 뒤 둘로 갈라지기까지의 시간(초)입니다.")]
        private float _splitDelay = 0.07f;
        [SerializeField, Min(0.01f), Tooltip("갈라진 뒤 배정된 높이까지 벌어지는 시간(초)입니다.")]
        private float _spreadDuration = 0.2f;

        private Vector2 _hand;
        private Vector2 _lane;
        private float _elapsed;
        private bool _spreading;

        /// <summary>생성된 위치를 직진 시작점으로 기억하고 손 위치에서 출발시킨다.</summary>
        public override void Initialize(ProjectileDataSO data, Vector2 direction, float damage, LayerMask targetMask,
            Vector2 origin, bool playLaunchSound = true)
        {
            base.Initialize(data, direction, damage, targetMask, origin, playLaunchSound);

            _lane = transform.position;
            // 벽 때문에 직진 시작점이 손보다 가까우면 손 위치도 그만큼 당긴다.
            float forward = Mathf.Min(_handOffset.x, Mathf.Abs(_lane.x - origin.x));
            _hand = origin + new Vector2(direction.x * forward, _handOffset.y);
            _elapsed = 0f;
            _spreading = true;
            _hitBox.enabled = false;
            transform.position = _hand;
        }

        // 앞으로는 일정하게 나아가고, 갈라진 뒤에는 높이를 바꾸며 나아가는 방향으로 기운다.
        protected override void Advance(float deltaTime)
        {
            if (!_spreading)
            {
                base.Advance(deltaTime);
                return;
            }

            _elapsed += deltaTime;
            float flightTime = _splitDelay + _spreadDuration;
            float forward = Mathf.Clamp01(_elapsed / flightTime);
            float spread = Mathf.Clamp01((_elapsed - _splitDelay) / _spreadDuration);
            float height = Mathf.SmoothStep(_hand.y, _lane.y, spread);
            transform.position = new Vector2(Mathf.Lerp(_hand.x, _lane.x, forward), height);

            float climbSpeed = (_lane.y - _hand.y) * 6f * spread * (1f - spread) / _spreadDuration;
            float forwardSpeed = Mathf.Abs(_lane.x - _hand.x) / flightTime;
            float tilt = Mathf.Atan2(climbSpeed, forwardSpeed) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, tilt);
            if (forward < 1f) return;

            _spreading = false;
            _hitBox.enabled = true;
        }
    }
}
