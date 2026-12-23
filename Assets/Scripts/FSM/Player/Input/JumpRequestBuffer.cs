namespace ProjectRE
{
    using UnityEngine;

    /// <summary>점프 입력을 잠시 기억하고 한 번만 쓰게 한다.</summary>
    public class JumpRequestBuffer
    {
        private readonly PlayerMotorData _motorData;
        private float _endTime;

        // 입력은 같은 Player에 있어 함께 사라진다.
        public JumpRequestBuffer(PlayerMotorData motorData, IAgentJumpInput jumpInput)
        {
            _motorData = motorData;
            jumpInput.OnJumpRequested += Remember;
        }

        public bool HasRequest => Time.time < _endTime;

        public void Consume() => _endTime = 0f;

        private void Remember() => _endTime = Time.time + _motorData.jumpBufferTime;
    }
}
