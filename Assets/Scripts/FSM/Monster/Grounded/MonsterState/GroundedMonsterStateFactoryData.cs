namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지상 Monster 판단·실행 State의 의존성 전달.</summary>
    public class GroundedMonsterStateFactoryData : GroundedStateFactoryData
    {
        public Transform Owner { get; set; }
        public float HomeX { get; set; }
        public GroundedMonsterBehaviorDataSO BehaviorData { get; set; }
        public GroundedMonsterTargetHandler Target { get; set; }
        public GroundedMonsterAttackHandler Attack { get; set; }
        public GroundedMonsterAnimator GroundedMonsterAnimator
        {
            get => (GroundedMonsterAnimator)Animator;
            set => Animator = value;
        }
    }
}
