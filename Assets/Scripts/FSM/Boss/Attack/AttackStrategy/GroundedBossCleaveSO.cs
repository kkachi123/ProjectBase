namespace ProjectRE
{
    using UnityEngine;

    /// <summary>타격 프레임에서 사각형 피해를 적용하고 모션 종료에서 공격을 완료한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Cleave")]
    public sealed class GroundedBossCleaveSO : GroundedBossBoxAttackSO
    {
        public override void OnFrame(int parameter) => TryApplyHitOnce();

        public override void OnAnimationEnd() => TryComplete();
    }
}
