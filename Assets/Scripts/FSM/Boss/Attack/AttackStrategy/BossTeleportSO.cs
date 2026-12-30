namespace ProjectRE
{
    using UnityEngine;

    /// <summary>다른 자리로 옮기기만 하고 끝난다.</summary>
    [CreateAssetMenu(menuName = "Boss/Teleport")]
    public sealed class BossTeleportSO : BossWarpAttackSO
    {
        // 나타나는 모션이 끝났다.
        public override void OnAnimationEnd() => TryComplete();
    }
}
