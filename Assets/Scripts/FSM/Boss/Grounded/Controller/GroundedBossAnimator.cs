namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지상 보스의 도약과 착지 모션 값을 전달한다.</summary>
    public sealed class GroundedBossAnimator : BossAnimator
    {
        private int _jumpAirborne, _travelLanding;

        // 보스 공통 값에 지상 보스 전용 파라미터를 더한다.
        public override void Initialize()
        {
            base.Initialize();
            var data = (GroundedBossAnimationDataSO)_animationData;
            _jumpAirborne = Animator.StringToHash(data.IsJumpAirborneBool);
            _travelLanding = Animator.StringToHash(data.IsTravelLandingBool);
        }

        // 도약 중 공중 모션을 전환한다.
        public void SetJumpAirborne(bool value) => _anim.SetBool(_jumpAirborne, value);
        // 이동 착지와 공격 착지를 구분한다.
        public void SetTravelLanding(bool value) => _anim.SetBool(_travelLanding, value);
    }
}
