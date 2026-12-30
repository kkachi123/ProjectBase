namespace ProjectRE
{
    using UnityEngine;

    /// <summary>타격 프레임에서 사각형 피해를 적용한 뒤 내디딘 만큼 전진하고, 모션 종료에서 공격을 완료한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Strike")]
    public sealed class GroundedBossStrikeSO : GroundedBossBoxAttackSO
    {
        [SerializeField, Min(0f), Tooltip("적중했을 때 피격 대상의 기본 넉백에 곱하는 값입니다.")]
        private float _knockbackMultiplier = 1f;
        [SerializeField, Tooltip("켜면 피격 대상을 수평으로만 밀어냅니다.")]
        private bool _pushHorizontally;
        [SerializeField, Min(0f), Tooltip("타격 직후 앞으로 옮기는 거리입니다. 시트의 기준점도 타격 장부터 같은 거리만큼 옮겨 둡니다.")]
        private float _advanceDistance;

        private BossEncounter _encounter;

        private protected override void InitializeGrounded(GroundedBossAttackContext context) => _encounter = context.Encounter;

        public override void OnFrame(int parameter)
        {
            // 타격 범위는 내딛기 전 위치를 기준으로 한다.
            if (TryApplyHitOnce(_knockbackMultiplier, _pushHorizontally) && _advanceDistance > 0f)
                Motor.WarpToX(_encounter.ClampX(Motor.transform.position.x + _advanceDistance * AttackDirection));
        }

        public override void OnAnimationEnd() => TryComplete();
    }
}
