namespace ProjectRE
{
    using UnityEngine;

    /// <summary>모든 보스가 함께 쓰는 등장과 공격 파라미터 이름.</summary>
    [CreateAssetMenu(menuName = "Boss/Animation Data")]
    public class BossAnimationDataSO : AgentAnimationDataSO
    {
        public string IsAttackBool = "IsAttack";
        public string AttackTypeInt = "AttackType";
        public string AttackStepInt = "AttackStep";
        public string IsEnteredBool = "IsEntered";
    }
}
