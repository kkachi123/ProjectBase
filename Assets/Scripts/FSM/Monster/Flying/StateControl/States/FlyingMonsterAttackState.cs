namespace ProjectRE
{
    /// <summary>선택한 비행 공격의 실행·이벤트 전달.</summary>
    public class FlyingMonsterAttackState : AttackState, IMonsterAttackAnimationEnd
    {
        private readonly FlyingMonsterStateData _data;
        public FlyingMonsterAttackState(FlyingMonsterStateData data) : base(data.FlyingAnimator) => _data = data;
        protected override void OnEnter()
        {
            _data.Attack.BeginAttack();
        }
        protected override void OnExecute(float deltaTime) => _data.Attack.Execute(deltaTime);
        public void FixedExecute(float deltaTime) => _data.Attack.FixedExecute(deltaTime);
        public override void OnAttackFrame(int attackStep) => _data.Attack.OnFrame(attackStep);
        public void OnAnimationEnd() => _data.Attack.OnAnimationEnd();
        protected override void OnExit() => _data.Attack.EndAttack();
    }
}
