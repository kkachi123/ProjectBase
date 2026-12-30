namespace ProjectRE
{
    using UnityEngine;

    [CreateAssetMenu(menuName = "Boss/Grounded/Animation Data")]
    public sealed class GroundedBossAnimationDataSO : BossAnimationDataSO
    {
        public string IsJumpAirborneBool = "IsJumpAirborne";
        public string IsTravelLandingBool = "IsTravelLanding";
        public string IsMovingBool = "IsMoving";
    }
}
