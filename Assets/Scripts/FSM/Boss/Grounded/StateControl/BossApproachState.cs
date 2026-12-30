namespace ProjectRE
{
    using UnityEngine;

    /// <summary>시작할 수 있는 패턴이 없는 동안 Player 쪽으로 걷는다.</summary>
    internal sealed class BossApproachState : AgentStateBase
    {
        private readonly BossApproach _approach;
        private readonly GroundedMotor2D _motor;
        private readonly GroundedBossAnimator _animator;
        private readonly BossEncounter _encounter;

        internal bool ShouldStart => Mathf.Abs(DeltaX) > _approach.StartDistance;
        internal bool HasArrived => Mathf.Abs(DeltaX) <= _approach.StopDistance;
        private float DeltaX => _encounter.PlayerPosition.x - _motor.transform.position.x;

        // 걷는 데 필요한 이동·모션 부품과 대상의 위치를 연결한다.
        internal BossApproachState(BossApproach approach, GroundedMotor2D motor, GroundedBossAnimator animator,
            BossEncounter encounter)
        {
            _approach = approach;
            _motor = motor;
            _animator = animator;
            _encounter = encounter;
        }

        protected override void OnEnter() => _animator.SetMoving(true);

        protected override void OnExecute(float deltaTime) =>
            _motor.Move(Vector2.right * Mathf.Sign(DeltaX), _approach.Speed);

        protected override void OnExit()
        {
            _motor.StopHorizontal();
            _animator.SetMoving(false);
        }
    }
}
