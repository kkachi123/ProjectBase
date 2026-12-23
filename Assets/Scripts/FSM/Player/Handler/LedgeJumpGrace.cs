namespace ProjectRE
{
    using UnityEngine;

    /// <summary>발판을 걸어서 벗어난 직후라 아직 점프할 수 있는지 판단한다.</summary>
    public class LedgeJumpGrace
    {
        private readonly PlayerMotorData _motorData;
        private readonly PlayerJumpRise2D _jumpRise;
        private float _endTime;

        // 감지기와 상승 부품은 같은 Player에 있어 함께 사라진다.
        public LedgeJumpGrace(PlayerMotorData motorData, GroundDetector groundDetector, PlayerJumpRise2D jumpRise)
        {
            _motorData = motorData;
            _jumpRise = jumpRise;
            groundDetector.OnGroundedChanged += HandleGroundedChanged;
            jumpRise.Started += End;
        }

        public bool IsActive() => Time.time < _endTime;

        // 점프로 떠났을 때도 허용하면 공중에서 두 번 뛴다.
        private void HandleGroundedChanged(bool isGrounded)
        {
            if (!isGrounded && !_jumpRise.IsRising)
                _endTime = Time.time + _motorData.ledgeJumpGraceTime;
        }

        private void End() => _endTime = 0f;
    }
}
