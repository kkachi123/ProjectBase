namespace ProjectRE
{
    using UnityEngine;

    internal sealed class DemonSlimeIdleState : AgentStateBase
    {
        protected override void OnEnter() { }
        protected override void OnExecute(float deltaTime) { }
    }

    internal sealed class DemonSlimeApproachState : AgentStateBase
    {
        private readonly DemonSlimeStateData _data;

        public DemonSlimeApproachState(DemonSlimeStateData data) => _data = data;

        protected override void OnEnter() { }

        protected override void OnExecute(float deltaTime) =>
            _data.BossAnimator.SetMoving(_data.Boss.ApproachPlayer());

        protected override void OnExit()
        {
            _data.Attack.ClearPursuit();
            _data.Movement.Stop();
            _data.BossAnimator.SetMoving(false);
        }
    }

    internal sealed class DemonSlimeAttackState : AttackState
    {
        private readonly DemonSlimeAttackHandler _attack;

        public DemonSlimeAttackState(DemonSlimeStateData data) : base(data.BossAnimator) => _attack = data.Attack;

        protected override void OnEnter()
        {
            _attack.BeginAttack();
            base.OnEnter();
        }

        public void FixedExecute(float deltaTime) => _attack.FixedExecute(deltaTime);
        public override void OnAttackFrame(int cue) => _attack.OnFrame((DemonSlimeAnimationCue)cue);

        protected override void OnExit()
        {
            _attack.EndAttack();
            base.OnExit();
        }
    }

    internal sealed class DemonSlimeRecoveryState : AgentStateBase
    {
        private readonly DemonSlimeStateData _data;
        private float _endsAt;

        public bool StaggerRequested { get; private set; }
        public bool IsComplete => Time.time >= _endsAt;

        public DemonSlimeRecoveryState(DemonSlimeStateData data) => _data = data;

        protected override void OnEnter()
        {
            StaggerRequested = false;
            float now = Time.time;
            var (attackType, duration) = _data.Attack.BeginRecovery(now);
            _data.BossAnimator.SetRecovery(attackType);
            _endsAt = now + duration;
        }

        public void RequestStagger() => StaggerRequested = true;
        protected override void OnExecute(float deltaTime) { }
        protected override void OnExit() => _data.BossAnimator.SetRecovery(0);
    }
}
