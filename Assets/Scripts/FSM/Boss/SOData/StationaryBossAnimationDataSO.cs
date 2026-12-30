namespace ProjectRE
{
    using UnityEngine;

    [CreateAssetMenu(menuName = "Boss/Stationary/Animation Data")]
    public sealed class StationaryBossAnimationDataSO : BossAnimationDataSO
    {
        public string IsEnteredBool = "IsEntered";
        public string AttackStepInt = "AttackStep";
    }
}
