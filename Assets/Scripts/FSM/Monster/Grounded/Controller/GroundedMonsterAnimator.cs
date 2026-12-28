namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    public enum GroundedMonsterAnimationBoolType { Grounded, Attack }
    public enum GroundedMonsterAnimationFloatType { MoveSpeed }
    public enum GroundedMonsterAnimationIntType { AttackType, AttackPhase }

    /// <summary>Agent 공통 Hit·Death와 Monster Grounded·Attack 표현 연결.</summary>
    public class GroundedMonsterAnimator : AgentAnimator, IGroundedAnimation, ICombatAnimation
    {
        private readonly Dictionary<GroundedMonsterAnimationBoolType, int> _boolParameters = new();
        private readonly Dictionary<GroundedMonsterAnimationFloatType, int> _floatParameters = new();
        private readonly Dictionary<GroundedMonsterAnimationIntType, int> _intParameters = new();

        public override void Initialize()
        {
            var data = (GroundedMonsterAnimationDataSO)_animationData;

            base.Initialize();
            Register(_boolParameters, GroundedMonsterAnimationBoolType.Grounded, data.IsGroundedBool);
            Register(_boolParameters, GroundedMonsterAnimationBoolType.Attack, data.IsAttackBool);
            Register(_floatParameters, GroundedMonsterAnimationFloatType.MoveSpeed, data.MoveSpeedFloat);
            Register(_intParameters, GroundedMonsterAnimationIntType.AttackType, data.AttackTypeInt);
            Register(_intParameters, GroundedMonsterAnimationIntType.AttackPhase, data.AttackPhaseInt);
        }

        public void SetGrounded(bool value) => SetBool(_boolParameters, GroundedMonsterAnimationBoolType.Grounded, value);
        public void SetMoveSpeed(float value) => SetFloat(_floatParameters, GroundedMonsterAnimationFloatType.MoveSpeed, value);
        public void SetAttack(bool value) => SetBool(_boolParameters, GroundedMonsterAnimationBoolType.Attack, value);
        public void SetAttackType(int value) => SetInteger(_intParameters, GroundedMonsterAnimationIntType.AttackType, value);
        public void SetAttackPhase(int value) => SetInteger(_intParameters, GroundedMonsterAnimationIntType.AttackPhase, value);
    }
}
