namespace ProjectRE
{
    using UnityEngine;

    /// <summary>낭떠러지나 벽 앞에서 멈추는 지상 Monster의 좌우 이동.</summary>
    public sealed class GroundedMonsterMovementHandler2D : GroundedMovementHandler2D
    {
        private readonly GroundedMotor2D _motor;
        private readonly LedgeDetector _ledgeDetector;
        private readonly WallDetector _wallDetector;

        public GroundedMonsterMovementHandler2D(GroundedMotor2D motor, GroundedMotorData data,
            LedgeDetector ledgeDetector, WallDetector wallDetector)
            : base(motor, data)
        {
            _motor = motor;
            _ledgeDetector = ledgeDetector;
            _wallDetector = wallDetector;
        }

        /// <summary>앞이 막혔거나 디딜 바닥이 없으면 방향만 돌리고 멈춘다.</summary>
        public override bool Move(Vector2 moveVec, float speed)
        {
            // 벽 검사가 바라보는 방향을 기준으로 하므로 먼저 돌아선다.
            _motor.Move(moveVec, 0f);
            if (moveVec.x != 0f && (_wallDetector.IsWallInFront() || !_ledgeDetector.HasGroundAhead(moveVec.x)))
                return false;

            return base.Move(moveVec, speed);
        }
    }
}
