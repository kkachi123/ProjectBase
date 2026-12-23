namespace ProjectRE
{
    using UnityEngine;

    /// <summary>타격 프레임에서 사각형 피해를 적용하고 모션 종료에서 공격을 완료한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Strike")]
    public sealed class GroundedBossStrikeSO : GroundedBossBoxAttackSO
    {
        [SerializeField, Min(0f), Tooltip("적중했을 때 피격 대상의 기본 넉백에 곱하는 값입니다.")]
        private float _knockbackMultiplier = 1f;
        [SerializeField, Tooltip("켜면 피격 대상을 수평으로만 밀어냅니다.")]
        private bool _pushHorizontally;

        public override void OnFrame(int parameter) => TryApplyHitOnce(_knockbackMultiplier, _pushHorizontally);

        public override void OnAnimationEnd() => TryComplete();
    }
}
