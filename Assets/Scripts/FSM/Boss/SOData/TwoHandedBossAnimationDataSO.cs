namespace ProjectRE
{
    using UnityEngine;

    /// <summary>두 손을 나눠 쓰는 보스의 모션 파라미터 이름.</summary>
    [CreateAssetMenu(menuName = "Boss/Rooted/Animation Data")]
    public sealed class TwoHandedBossAnimationDataSO : BossAnimationDataSO
    {
        public string IsRightHandBool = "IsRightHand";
    }
}
