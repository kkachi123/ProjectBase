namespace ProjectRE
{
    public interface IHitAnimation
    {
        void SetHit(bool value);
    }

    public interface IDeathAnimation
    {
        void SetDeath(bool value);
    }

    public interface IGroundedAnimation
    {
        void SetGrounded(bool value);
        void SetMoveSpeed(float value);
    }

    public interface IAirborneAnimation
    {
        void SetJump(bool value);
        void SetFall(bool value);
    }

    public interface ICombatAnimation
    {
        void SetAttack(bool value);
        void SetAttackType(int attackType);
    }

    public interface IComboAnimation : ICombatAnimation
    {
        /// <summary>공격을 시작할 콤보 타(1부터)를 정한다.</summary>
        void SetComboStep(int step);
        /// <summary>콤보의 마지막 타로 넘어갈 수 있는지 정한다.</summary>
        void SetFinisherUnlocked(bool value);
        void SetComboTrigger();
        void ResetComboTrigger();
    }

    public interface IWallSlideAnimation
    {
        void SetWallSlide(bool value);
    }

    public interface IDashAnimation
    {
        void SetDash(bool value);
    }
}
