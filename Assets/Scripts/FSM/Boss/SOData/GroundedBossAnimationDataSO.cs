namespace ProjectRE
{
    using UnityEngine;

    [CreateAssetMenu(menuName = "Boss/Grounded/Animation Data")]
    public sealed class GroundedBossAnimationDataSO : AgentAnimationDataSO
    {
        public string IsAttackBool = "IsAttack";
        public string AttackTypeInt = "AttackType";
        public string IsJumpAirborneBool = "IsJumpAirborne";
        public string IsTravelLandingBool = "IsTravelLanding";
    }
}
