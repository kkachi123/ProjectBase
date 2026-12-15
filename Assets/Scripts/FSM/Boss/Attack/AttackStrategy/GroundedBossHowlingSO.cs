namespace ProjectRE
{
    using UnityEngine;

    /// <summary>포효 프레임에 사각형 타격을 한 번 적용하고 수평 넉백을 준다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Howling")]
    public sealed class GroundedBossHowlingSO : GroundedBossBoxAttackSO
    {
        [SerializeField, Min(0f), Tooltip("포효가 적중했을 때 피격 대상의 기본 넉백에 곱하는 값입니다.")]
        private float _knockbackMultiplier = 1f;

        public override void OnFrame(int parameter) => TryApplyHitOnce(_knockbackMultiplier, pushHorizontally: true);

        public override void OnAnimationEnd() => TryComplete();
    }
}
