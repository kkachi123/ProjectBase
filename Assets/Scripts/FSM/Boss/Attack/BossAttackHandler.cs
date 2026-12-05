namespace ProjectRE
{
    /// <summary>완료된 보스 공격을 회복 State에 전달하고 회복 진입 시 해당 공격의 쿨타임을 시작한다.</summary>
    public abstract class BossAttackHandler : EnemyAttackHandler<BossAttackSO>
    {
        private ICombatAnimation _animation;
        private EquippedAttack _completed;
        private float _direction;

        internal bool IsComplete => ActiveAttack.IsComplete;

        protected void Initialize(ICombatAnimation animation) => _animation = animation;

        protected T EquipAttack<T>(T source, int animationType) where T : BossAttackSO =>
            RegisterAttack(source, animationType, new AttackCooldown());

        /// <summary>공격이 예약된 시점의 좌우 방향을 실행에 전달한다.</summary>
        internal bool TryPrepareAttack(float distance, float direction, float now)
        {
            if (!TryPrepareAttack(distance, now))
                return false;

            _direction = direction;
            return true;
        }

        protected override void OnBeginAttack(EquippedAttack attack)
        {
            _completed = null;
            _animation.SetAttackType(attack.AnimatorAttackType);
            attack.Attack.Begin(_direction);
        }

        // 정상 완료 정보는 Attack.Exit 이후 Recovery.Enter에 전달한다.
        protected override void OnEndAttack(EquippedAttack attack) =>
            _completed = attack.Attack.IsComplete ? attack : null;

        /// <summary>직전 완료 공격의 회복 모션·시간을 반환하고 해당 슬롯의 쿨타임을 설정한다.</summary>
        internal (int AttackType, float Duration) BeginRecovery(float now)
        {
            var completed = _completed;
            _completed = null;
            StartCooldown(completed.Cooldown, completed.Attack.Cooldown, now);
            return (completed.AnimatorAttackType, completed.Attack.RecoveryDuration);
        }

        protected override void ClearRuntimeReferences()
        {
            base.ClearRuntimeReferences();
            _completed = null;
            _animation = null;
        }
    }
}
