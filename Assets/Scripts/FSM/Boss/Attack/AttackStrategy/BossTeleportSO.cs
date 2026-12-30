namespace ProjectRE
{
    using UnityEngine;

    /// <summary>사라졌다가 Player를 기준으로 정한 자리에 나타난다.</summary>
    [CreateAssetMenu(menuName = "Boss/Teleport")]
    public sealed class BossTeleportSO : BossAttackSO
    {
        [SerializeField, Tooltip("나타날 자리입니다. X는 Player에서 떨어진 거리(오른쪽이 양수), Y는 바닥에서 뜬 높이입니다. 그쪽에 자리가 없으면 반대쪽에 나타납니다.")]
        private Vector2 _arrivalOffset;
        [SerializeField, Min(0f), Tooltip("사라진 뒤 나타나기까지의 시간(초)입니다.")]
        private float _hiddenTime = 0.3f;

        private BossEncounter _encounter;
        private BossWarpMotor2D _motor;
        private StationaryBossAnimator _animator;
        private bool _isHidden;
        private float _appearAt;

        private protected override void OnInitialize(BossAttackContext context)
        {
            _encounter = context.Encounter;
            _motor = context.Owner.GetComponent<BossWarpMotor2D>();
            _animator = context.Owner.GetComponent<StationaryBossAnimator>();
        }

        protected override void OnBegin(float direction) => _animator.SetAttackStep(0);

        // 사라지는 모션이 끝났다.
        public override void OnFrame(int parameter)
        {
            SetHidden(true);
            _appearAt = Time.time + _hiddenTime;
        }

        public override void FixedExecute(float deltaTime)
        {
            if (_isHidden && Time.time >= _appearAt)
                Appear();
        }

        // 나타나는 모션이 끝났다.
        public override void OnAnimationEnd() => TryComplete();

        // 사라진 동안 공격이 취소되면 그 자리에 다시 나타난다.
        public override void End()
        {
            if (_isHidden)
                SetHidden(false);
        }

        // 그사이 움직인 Player를 기준으로 자리를 잡고 Player 쪽을 본다.
        private void Appear()
        {
            // 판정이 꺼져 있으면 몸통 크기를 알 수 없으므로 먼저 켠다.
            SetHidden(false);
            float playerX = _encounter.PlayerPosition.x;
            float x = playerX + _arrivalOffset.x;
            // 정한 쪽이 구역 경계에 막히면 Player와 겹치지 않게 반대쪽을 쓴다.
            if (_encounter.ClampX(x) != x)
                x = playerX - _arrivalOffset.x;
            _motor.WarpTo(new Vector2(x, _motor.FloorY + _arrivalOffset.y));
            _motor.Face(playerX - x);
            _animator.SetAttackStep(1);
        }

        private void SetHidden(bool value)
        {
            _isHidden = value;
            _motor.SetPresent(!value);
        }
    }
}
