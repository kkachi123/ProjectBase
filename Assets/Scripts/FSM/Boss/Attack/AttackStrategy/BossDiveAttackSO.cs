namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Player 위에 나타나 겨눈 뒤 바닥까지 내리꽂고, 찍은 자리에 큰 불기둥을 세운다.</summary>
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

        private FirePillarPool _pillars;
        private bool _isFalling;
        private bool _hasLanded;

        private protected override void OnInitialize(BossAttackContext context)
        {
            base.OnInitialize(context);
            _pillars = new FirePillarPool(context.Owner.gameObject.scene, _pillar, _damage, _targetMask);
        }

        protected override void OnBegin(float direction)
        {
            base.OnBegin(direction);
            _isFalling = false;
            _hasLanded = false;
        }

        // 겨눔이 끝나면 떨어지고, 꽂힘이 끝나면 공격을 마친다.
        public override void OnAnimationEnd()
        {
            if (_hasLanded)
                TryComplete();
            else
                _isFalling = true;
        }

        public override void FixedExecute(float deltaTime)
        {
            base.FixedExecute(deltaTime);
            if (_isFalling && Motor.Descend(_fallSpeed))
                Land();
        }

        public override void End()
        {
            base.End();
            _pillars.ExtinguishAll();
        }

        private void Land()
        {
            _isFalling = false;
            _hasLanded = true;
            Animator.SetAttackStep(2);
            Vector2 strike = Motor.transform.TransformPoint(new Vector2(_strikeDistance, 0f));
            _pillars.Ignite(new Vector2(strike.x, Motor.FloorY));
            Managers.Instance.Sound.Play(_landSound);
        }
    }
}
