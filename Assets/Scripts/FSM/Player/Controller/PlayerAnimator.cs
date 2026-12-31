namespace ProjectRE
{
    using UnityEngine;

    public class PlayerAnimator : AgentAnimator, IGroundedAnimation, IAirborneAnimation, IComboAnimation, IDashAnimation, IWallSlideAnimation
    {
        private int _grounded, _moveSpeed, _jump, _fall, _dash, _wallSlide;
        private int _attacking, _attackType, _comboStep, _finisherUnlocked, _combo;

        public override void Initialize()
        {
            base.Initialize();
            var data = (PlayerAnimationDataSO)_animationData;
            _grounded = Animator.StringToHash(data.IsGroundedBool);
            _moveSpeed = Animator.StringToHash(data.MoveSpeedFloat);
            _jump = Animator.StringToHash(data.IsJumpBool);
            _fall = Animator.StringToHash(data.IsFallBool);
            _dash = Animator.StringToHash(data.IsDashBool);
            _wallSlide = Animator.StringToHash(data.IsWallSlideBool);
            _attacking = Animator.StringToHash(data.IsAttackBool);
            _attackType = Animator.StringToHash(data.AttackTypeInt);
            _comboStep = Animator.StringToHash(data.ComboStepInt);
            _finisherUnlocked = Animator.StringToHash(data.IsFinisherUnlockedBool);
            _combo = Animator.StringToHash(data.ComboTrigger);
        }

        public void SetGrounded(bool value) => _anim.SetBool(_grounded, value);
        public void SetMoveSpeed(float value) => _anim.SetFloat(_moveSpeed, value);
        public void SetJump(bool value) => _anim.SetBool(_jump, value);
        public void SetFall(bool value) => _anim.SetBool(_fall, value);
        public void SetDash(bool value) => _anim.SetBool(_dash, value);
        public void SetWallSlide(bool value) => _anim.SetBool(_wallSlide, value);

        public void SetAttack(bool value) => _anim.SetBool(_attacking, value);
        public void SetAttackType(int attackType) => _anim.SetInteger(_attackType, attackType);
        public void SetComboStep(int step) => _anim.SetInteger(_comboStep, step);
        public void SetFinisherUnlocked(bool value) => _anim.SetBool(_finisherUnlocked, value);
        public void SetComboTrigger() => _anim.SetTrigger(_combo);
        public void ResetComboTrigger() => _anim.ResetTrigger(_combo);
    }
}
