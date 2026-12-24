namespace ProjectRE
{
    using System.Collections.Generic;

    public enum PlayerAnimationBoolType
    {
        Grounded,
        Jump,
        Fall,
        Attack,
        Dash,
        WallSlide,
        FinisherUnlocked,
    }

    public enum PlayerAnimationFloatType
    {
        MoveSpeed,
    }

    public enum PlayerAnimationIntType
    {
        AttackType,
        ComboStep,
    }

    public enum PlayerAnimationTriggerType
    {
        Combo,
    }

    public class PlayerAnimator : AgentAnimator, IGroundedAnimation, IAirborneAnimation, IComboAnimation, IDashAnimation, IWallSlideAnimation
    {
        private readonly Dictionary<PlayerAnimationBoolType, int> _boolParameters = new();
        private readonly Dictionary<PlayerAnimationFloatType, int> _floatParameters = new();
        private readonly Dictionary<PlayerAnimationIntType, int> _intParameters = new();

        private readonly Dictionary<PlayerAnimationTriggerType, int> _triggerParameters = new();

        public override void Initialize()
        {
            base.Initialize();
            var playerData = (PlayerAnimationDataSO)_animationData;

            Register(_boolParameters, PlayerAnimationBoolType.Grounded, playerData.IsGroundedBool);
            Register(_boolParameters, PlayerAnimationBoolType.Jump, playerData.IsJumpBool);
            Register(_boolParameters, PlayerAnimationBoolType.Fall, playerData.IsFallBool);
            Register(_boolParameters, PlayerAnimationBoolType.Attack, playerData.IsAttackBool);
            Register(_boolParameters, PlayerAnimationBoolType.Dash, playerData.IsDashBool);
            Register(_boolParameters, PlayerAnimationBoolType.WallSlide, playerData.IsWallSlideBool);
            Register(_boolParameters, PlayerAnimationBoolType.FinisherUnlocked, playerData.IsFinisherUnlockedBool);
            Register(_floatParameters, PlayerAnimationFloatType.MoveSpeed, playerData.MoveSpeedFloat);
            Register(_intParameters, PlayerAnimationIntType.AttackType, playerData.AttackTypeInt);
            Register(_intParameters, PlayerAnimationIntType.ComboStep, playerData.ComboStepInt);
            Register(_triggerParameters, PlayerAnimationTriggerType.Combo, playerData.ComboTrigger);
        }

        public void SetGrounded(bool value) => SetBool(_boolParameters, PlayerAnimationBoolType.Grounded, value);
        public void SetMoveSpeed(float value) => SetFloat(_floatParameters, PlayerAnimationFloatType.MoveSpeed, value);
        public void SetJump(bool value) => SetBool(_boolParameters, PlayerAnimationBoolType.Jump, value);
        public void SetFall(bool value) => SetBool(_boolParameters, PlayerAnimationBoolType.Fall, value);
        public void SetAttack(bool value) => SetBool(_boolParameters, PlayerAnimationBoolType.Attack, value);
        public void SetAttackType(int attackType) => SetInteger(_intParameters, PlayerAnimationIntType.AttackType, attackType);

        public void SetComboStep(int step) => SetInteger(_intParameters, PlayerAnimationIntType.ComboStep, step);
        public void SetFinisherUnlocked(bool value) => SetBool(_boolParameters, PlayerAnimationBoolType.FinisherUnlocked, value);
        public void SetComboTrigger() => Trigger(_triggerParameters, PlayerAnimationTriggerType.Combo);
        public void ResetComboTrigger() => ResetTrigger(_triggerParameters, PlayerAnimationTriggerType.Combo);
        public void SetDash(bool value) => SetBool(_boolParameters, PlayerAnimationBoolType.Dash, value);

        public void SetWallSlide(bool value) => SetBool(_boolParameters, PlayerAnimationBoolType.WallSlide, value);
    }
}
