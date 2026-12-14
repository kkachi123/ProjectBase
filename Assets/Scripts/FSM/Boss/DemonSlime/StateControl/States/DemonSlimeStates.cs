namespace ProjectRE
{
    using UnityEngine;

    /// <summary>전투 구역에 살아 있는 Player가 진입할 때까지 대기한다.</summary>
    internal sealed class DemonSlimeIdleState : AgentStateBase
    {
        protected override void OnEnter() { }
        protected override void OnExecute(float deltaTime) { }
    }

    /// <summary>공격 전이가 성립하지 않은 프레임의 접근 이동과 정지 자세를 처리한다.</summary>
    internal sealed class DemonSlimeApproachState : AgentStateBase
    {
        private readonly DemonSlimeStateData _data;

        public DemonSlimeApproachState(DemonSlimeStateData data) => _data = data;

        protected override void OnEnter() { }

        /// <summary>준비된 패턴의 사거리까지 접근하고 다음 단계 대기 중에는 정지한다.</summary>
        protected override void OnExecute(float deltaTime)
        {
            float playerX = _data.Encounter.PlayerPosition.x;
            float ownerX = _data.Owner.position.x;
            if (!_data.Ground.IsGrounded || !_data.Attack.CanApproach(Mathf.Abs(playerX - ownerX), Time.time))
            {
                StopMoving();
                return;
            }

            float difference = _data.Encounter.ClampX(playerX) - ownerX;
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
