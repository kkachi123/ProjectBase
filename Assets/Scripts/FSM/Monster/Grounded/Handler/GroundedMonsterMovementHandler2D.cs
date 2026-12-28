namespace ProjectRE
{
    using UnityEngine;

    /// <summary>낭떠러지 앞에서 멈추는 지상 Monster의 좌우 이동.</summary>
    public sealed class GroundedMonsterMovementHandler2D : GroundedMovementHandler2D
    {
        private readonly GroundedMotor2D _motor;
        private readonly LedgeDetector _ledgeDetector;

        public GroundedMonsterMovementHandler2D(GroundedMotor2D motor, GroundedMotorData data, LedgeDetector ledgeDetector)
            : base(motor, data)
        {
            _motor = motor;
            _ledgeDetector = ledgeDetector;
        }

        /// <summary>앞에 디딜 바닥이 없으면 방향만 돌리고 멈춘다.</summary>
        public override bool HandleMove(Vector2 moveVec)
        {
            if (moveVec.x == 0f || _ledgeDetector.HasGroundAhead(moveVec.x))
                return base.HandleMove(moveVec);

            _motor.Move(moveVec, 0f);
            return false;
        }
    }
}
