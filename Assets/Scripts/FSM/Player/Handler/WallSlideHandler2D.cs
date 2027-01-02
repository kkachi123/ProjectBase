namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>벽에 붙을 수 있는지 판단하고 미끄러짐을 실행한다. 상태 전이는 Transition에서 처리한다.</summary>
    public class WallSlideHandler2D
    {
        private readonly PlayerMotorData _motorData;
        private readonly GroundedMotor2D _motor;
        private readonly GroundDetector _groundDetector;
        private readonly WallDetector _wallDetector;
        private readonly IAgentMovementInput _movementInput;

        private float _wallDirection;

        /// <summary>벽에 붙은 순간 벽의 방향(오른쪽 1, 왼쪽 -1)을 전달한다.</summary>
        public event Action<float> SlideStarted;
        /// <summary>벽에서 떨어진 순간을 전달한다.</summary>
        public event Action SlideEnded;

        public WallSlideHandler2D(PlayerMotorData motorData, GroundedMotor2D motor, GroundDetector groundDetector,
            WallDetector wallDetector, IAgentMovementInput movementInput)
        {
            _motorData = motorData;
            _motor = motor;
            _groundDetector = groundDetector;
            _wallDetector = wallDetector;
            _movementInput = movementInput;
        }

        /// <summary>공중에서 닿은 벽 쪽으로 입력하고 있는지 확인한다.</summary>
        public bool CanSlide()
        {
            float input = _movementInput.GetMovementInput().x;
            return input != 0f
                && !_groundDetector.IsGrounded
                && _wallDetector.IsTouchingWall(Mathf.Sign(input), _motorData.climbableLayers);
        }

        public void BeginSlide()
        {
            _wallDirection = Mathf.Sign(_movementInput.GetMovementInput().x);
            SlideStarted?.Invoke(_wallDirection);
            ExecuteSlide();
        }

        public void EndSlide() => SlideEnded?.Invoke();

        /// <summary>벽 쪽으로 밀어 접촉을 유지하며 일정한 속도로 내려간다.</summary>
        public void ExecuteSlide()
        {
            _motor.Move(new Vector2(_wallDirection, 0f), _motorData.moveSpeed);
            _motor.Descend(_motorData.wallSlideSpeed);
        }
    }
}
