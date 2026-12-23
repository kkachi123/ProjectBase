namespace ProjectRE
{
    using UnityEngine;

    /// <summary>벽 점프를 실행하고 같은 쪽 벽에서 다시 뛸 수 있는지 판단한다. 상태 전이는 Transition에서 처리한다.</summary>
    public class WallJumpHandler2D
    {
        private const float NoWall = 0f;

        private readonly PlayerMotorData _motorData;
        private readonly GroundedMotor2D _motor;
        private readonly PlayerJumpRise2D _jumpRise;

        // 벽의 방향은 오른쪽 1, 왼쪽 -1이다.
        private float _wallDirection;
        // 마지막으로 차고 나온 벽. 반대쪽 벽에 붙거나 착지하면 비운다.
        private float _usedWallDirection = NoWall;
        private float _steeringLockEndTime;

        /// <summary>벽 점프 직후 방향 입력을 무시하는 동안 true.</summary>
        public bool IsSteeringLocked => Time.time < _steeringLockEndTime;

        // 감지기는 같은 Player에 있어 함께 사라진다.
        public WallJumpHandler2D(PlayerMotorData motorData, GroundedMotor2D motor, PlayerJumpRise2D jumpRise,
            GroundDetector groundDetector)
        {
            _motorData = motorData;
            _motor = motor;
            _jumpRise = jumpRise;
            groundDetector.OnGroundedChanged += HandleGroundedChanged;
        }

        /// <summary>붙은 벽을 기억하고, 반대쪽 벽이면 이전 벽의 제한을 푼다.</summary>
        public void HandleSlideStarted(float wallDirection)
        {
            _wallDirection = wallDirection;
            if (_wallDirection != _usedWallDirection)
                _usedWallDirection = NoWall;
        }

        public bool CanJump() => _wallDirection != _usedWallDirection;

        /// <summary>벽 반대쪽 위로 튕기고 방향 입력을 잠시 막는다.</summary>
        public void Jump()
        {
            _usedWallDirection = _wallDirection;
            _steeringLockEndTime = Time.time + _motorData.wallJumpSteeringLockTime;
            _motor.Move(new Vector2(-_wallDirection, 0f), _motorData.wallJumpHorizontalSpeed);
            _jumpRise.Begin();
        }

        private void HandleGroundedChanged(bool isGrounded)
        {
            if (isGrounded)
                _usedWallDirection = NoWall;
        }
    }
}
