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

            float difference = _data.Encounter.ClampX(_data.Encounter.PlayerPosition.x) - _data.Owner.position.x;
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
}
