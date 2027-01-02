namespace ProjectRE
{
    using UnityEngine;

    /// <summary>마지막으로 붙은 벽에서 벽 점프를 실행한다. 상태 전이는 Transition에서 처리한다.</summary>
    public class WallJumpHandler2D
    {
        private readonly PlayerMotorData _motorData;
        private readonly GroundedMotor2D _motor;
        private readonly PlayerJumpRise2D _jumpRise;

        // 벽의 방향은 오른쪽 1, 왼쪽 -1이다.
        private float _wallDirection;
        private float _steeringLockEndTime;

        /// <summary>벽 점프 직후 방향 입력을 무시하는 동안 true.</summary>
        public bool IsSteeringLocked => Time.time < _steeringLockEndTime;

        public WallJumpHandler2D(PlayerMotorData motorData, GroundedMotor2D motor, PlayerJumpRise2D jumpRise)
        {
            _motorData = motorData;
            _motor = motor;
            _jumpRise = jumpRise;
        }

        public void HandleSlideStarted(float wallDirection) => _wallDirection = wallDirection;

        /// <summary>벽 반대쪽 위로 튕기고 방향 입력을 잠시 막는다.</summary>
        public void Jump()
        {
            _steeringLockEndTime = Time.time + _motorData.wallJumpSteeringLockTime;
            _motor.Move(new Vector2(-_wallDirection, 0f), _motorData.wallJumpHorizontalSpeed);
            _jumpRise.Begin();
        }
    }
}
