namespace ProjectRE
{
    using System;

    /// <summary>공격 요청을 시작 조건이 충족될 때까지 유지하고, 공격이 시작되면 AttackState로 전이한다.</summary>
    public class AttackTransition : InputRequestTransition
    {
        private readonly IAgentCombatInput _combatInput;
        private readonly IAttackStarter _attackStarter;

        public AttackTransition(IAgentCombatInput combatInput, IAttackStarter attackStarter)
            : base(keepRequestUntilStart: true)
        {
            _combatInput = combatInput;
            _attackStarter = attackStarter;
        }

        public override Type NextStateType => typeof(AttackState);

        protected override void AddRequestListener(Action onRequested) => _combatInput.OnAttackRequested += onRequested;
        protected override void RemoveRequestListener(Action onRequested) => _combatInput.OnAttackRequested -= onRequested;
        protected override bool CanStart() => _attackStarter.TryStartAttack();
    }
}
