namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Player 위에 나타나 겨눈 뒤 바닥까지 내리꽂고, 찍은 자리에 큰 불기둥을 세우고 양옆으로 불을 번지게 한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Dive")]
    public sealed class BossDiveAttackSO : BossWarpAttackSO
    {
        [Header("하강")]
        [SerializeField, Min(0.1f)] private float _fallSpeed = 12f;
        [SerializeField, Min(0f), Tooltip("보스 중심에서 지팡이가 찍는 자리까지의 앞쪽 거리입니다.")]
        private float _strikeDistance = 1.1f;
        [SerializeField, Tooltip("바닥에 꽂히는 순간 재생합니다.")]
        private SoundCue _landSound;

        [Header("불기둥")]
        [SerializeField] private FirePillar2D _pillar;
        [SerializeField, Min(0f)] private float _damage = 2f;
        [SerializeField] private LayerMask _targetMask;

        [Header("번지는 불")]
        [SerializeField] private FirePillar2D _floorFire;
        [SerializeField, Min(0f)] private float _floorFireDamage = 1f;
        [SerializeField, Min(0.5f), Tooltip("불 사이의 거리입니다. 불 그림의 폭에 맞춥니다.")]
        private float _floorFireSpacing = 2f;
        [SerializeField, Min(0f), Tooltip("다음 불로 번지는 시간(초)입니다.")]
        private float _floorFireInterval = 0.1f;

        private FirePillarPool _pillars;
        private FirePillarSpread _spread;
        private bool _isFalling;
        private bool _hasLanded;
        private bool _hasRecovered;

        private protected override void OnInitialize(BossAttackContext context)
        {
            base.OnInitialize(context);
            var scene = context.Owner.gameObject.scene;
            _pillars = new FirePillarPool(scene, _pillar, _damage, _targetMask);
            _spread = new FirePillarSpread(new FirePillarPool(scene, _floorFire, _floorFireDamage, _targetMask),
                context.Encounter, _floorFireSpacing, _floorFireInterval);
        }

        protected override void OnBegin(float direction)
        {
            base.OnBegin(direction);
            _isFalling = false;
            _hasLanded = false;
            _hasRecovered = false;
        }

        // 겨눔이 끝나면 떨어진다. 꽂힘이 끝나도 번진 불이 꺼질 때까지 공격을 이어 간다.
        public override void OnAnimationEnd()
        {
            if (_hasLanded)
                _hasRecovered = true;
            else
                _isFalling = true;
        }

        public override void FixedExecute(float deltaTime)
        {
            base.FixedExecute(deltaTime);
            if (_isFalling && Motor.Descend(_fallSpeed))
                Land();

            _spread.Tick();
            if (_hasRecovered && !_spread.IsActive)
                TryComplete();
        }

        public override void End()
        {
            base.End();
            _pillars.ExtinguishAll();
            _spread.Stop();
        }

        private void Land()
        {
            _isFalling = false;
            _hasLanded = true;
            Animator.SetAttackStep(2);
            Vector2 strike = Motor.transform.TransformPoint(new Vector2(_strikeDistance, 0f));
            var strikePoint = new Vector2(strike.x, Motor.FloorY);
            _pillars.Ignite(strikePoint);
            _spread.Begin(strikePoint);
            Managers.Instance.Sound.Play(_landSound);
        }
    }
}
