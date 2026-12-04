namespace ProjectRE
{
    using System;

    internal sealed class BossAttackState : AttackState
    {
        private readonly BossAttackHandler _attack;
        private readonly Func<bool> _canExecute;

        public BossAttackState(ICombatAnimation animator, BossAttackHandler attack, Func<bool> canExecute) : base(animator)
        {
            _attack = attack;
            _canExecute = canExecute;
        }

        protected override void OnEnter()
        {
            _attack.BeginAttack();
            base.OnEnter();
        }

        public void FixedExecute(float deltaTime)
        {
            if (_canExecute())
                _attack.FixedExecute(deltaTime);
        }

        public override void OnAttackFrame(int cue)
        {
            if (_canExecute())
                _attack.OnFrame(cue);
        }

        protected override void OnExit()
        {
            _attack.EndAttack();
            base.OnExit();
        }
    }
}
