namespace ProjectRE
{
    using UnityEngine;

    /// <summary>벽에서 떨어진 직후라 아직 벽 점프할 수 있는지 판단한다.</summary>
    public class WallJumpGrace
    {
        private readonly PlayerMotorData _motorData;
        private float _endTime;

        // 두 부품은 같은 Player에 있어 함께 사라진다.
        public WallJumpGrace(PlayerMotorData motorData, WallSlideHandler2D wallSlide, PlayerJumpRise2D jumpRise)
        {
            _motorData = motorData;
            wallSlide.SlideEnded += Begin;
            jumpRise.Started += End;
        }

        public bool IsActive() => Time.time < _endTime;

        private void Begin() => _endTime = Time.time + _motorData.wallJumpGraceTime;

        // 벽 점프로 떠났을 때도 허용하면 공중에서 두 번 뛴다.
        private void End() => _endTime = 0f;
    }
}
