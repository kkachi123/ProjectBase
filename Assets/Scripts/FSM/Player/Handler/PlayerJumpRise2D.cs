namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>
    /// 점프 상승을 실행하고 끝낸다. 키를 누르는 동안 정해진 시간까지 일정한 속도로 오르고, 떼면 상승을 끊는다.
    /// State와 따로 움직여 상승 중 공격해도 높이가 같다.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerJumpRise2D : MonoBehaviour
    {
        private Rigidbody2D _rigidbody;
        private PlayerMotorData _motorData;
        private IAgentJumpInput _jumpInput;
        private float _elapsedTime;

        public bool IsRising { get; private set; }

        /// <summary>상승을 시작한 순간 호출된다.</summary>
        public event Action Started;

        public void Initialize(PlayerMotorData motorData, IAgentJumpInput jumpInput)
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _motorData = motorData;
            _jumpInput = jumpInput;
        }

        public void Begin()
        {
            IsRising = true;
            _elapsedTime = 0f;
            _rigidbody.linearVelocityY = _motorData.jumpSpeed;
            Started?.Invoke();
        }

        /// <summary>현재 속도는 그대로 두고 상승 제어만 끝낸다.</summary>
        public void Stop() => IsRising = false;

        private void FixedUpdate()
        {
            if (!IsRising)
                return;

            // 정점을 지났거나 천장·Dash·벽 붙기가 위로 가는 속도를 없앴다.
            if (_rigidbody.linearVelocityY <= 0f)
            {
                Stop();
                return;
            }

            if (_elapsedTime >= _motorData.minJumpRiseTime && !_jumpInput.IsJumpHeld)
            {
                _rigidbody.linearVelocityY = 0f;
                Stop();
                return;
            }

            if (_elapsedTime < _motorData.maxJumpRiseTime)
                _rigidbody.linearVelocityY = _motorData.jumpSpeed;
            _elapsedTime += Time.fixedDeltaTime;
        }
    }
}
