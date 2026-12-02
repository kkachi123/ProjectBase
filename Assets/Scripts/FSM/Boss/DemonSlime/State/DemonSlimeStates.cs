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

        protected override void OnExecute(float deltaTime)
        {
            if (!_data.Ground.IsGrounded || !_data.Attack.HasReadyAttack(Time.time))
            {
                StopMoving();
                return;
            }

            float difference = _data.Encounter.ClampX(_data.Encounter.PlayerX) - _data.Owner.position.x;
            if (Mathf.Abs(difference) <= 0.05f)
            {
                StopMoving();
                return;
            }

            float input = Mathf.Clamp(difference / (_data.MotorData.moveSpeed * Time.fixedDeltaTime), -1f, 1f);
            _data.Movement.HandleMove(new Vector2(input, 0f));
            _data.BossAnimator.SetMoving(true);
        }

        protected override void OnExit() => StopMoving();

        private void StopMoving()
        {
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

        public bool IsComplete => Time.time >= _endsAt;

        public DemonSlimeRecoveryState(DemonSlimeStateData data) => _data = data;

        protected override void OnEnter()
        {
            float now = Time.time;
            var (attackType, duration) = _data.Attack.BeginRecovery(now);
            _data.BossAnimator.SetRecovery(attackType);
            _endsAt = now + duration;
        }

        protected override void OnExecute(float deltaTime) { }
        protected override void OnExit() => _data.BossAnimator.SetRecovery(0);
    }
}
