namespace ProjectRE
{
    using UnityEngine;

    /// <summary>처음 맞은 대상 앞에서 멈추는 돌진.</summary>
    [CreateAssetMenu(fileName = "FlyingContinuousRushAttack", menuName = "ProjectRE/Monster/Flying Continuous Rush")]
    public class FlyingContinuousRushAttackSO : FlyingRushAttackSO
    {
        protected override bool StopsOnHit => true;
    }
}
