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

        protected override void OnExecute(float deltaTime)
        {
            // 모든 슬롯이 쿨타임이면 접근 상태에서 정지한 채 공격 조건을 재평가한다.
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
