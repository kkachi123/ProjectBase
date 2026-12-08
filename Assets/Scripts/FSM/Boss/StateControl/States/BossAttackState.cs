namespace ProjectRE
{
    using System;

    /// <summary>예약 공격을 시작하고 물리 스텝·타격 Cue·종료를 Handler에 전달한다.</summary>
    /// <remarks>물리 이동과 Cue를 실행할 수 있는 조건은 보스별 Factory가 전달한다.</remarks>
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

        public override void OnAttackAnimationEnd()
        {
            if (_canExecute())
                _attack.OnAnimationEnd();
        }

        protected override void OnExit()
        {
            _attack.EndAttack();
            base.OnExit();
        }
    }
}
