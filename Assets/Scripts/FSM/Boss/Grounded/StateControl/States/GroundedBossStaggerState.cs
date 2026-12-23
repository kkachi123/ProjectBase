namespace ProjectRE
{
    using UnityEngine;

    /// <summary>개체당 한 번 연계를 끊고 지정 시간 동안 피격 자세를 유지한다.</summary>
    internal sealed class GroundedBossStaggerState : HitState
    {
        private readonly GroundedBossStateData _data;
        private float _endsAt;

        internal bool HasStaggered { get; private set; }
        internal bool IsFinished => Time.time >= _endsAt;

        // 공용 피격 모션과 그로기 실행에 필요한 전투 구성을 연결한다.
        internal GroundedBossStaggerState(GroundedBossStateData data) : base(data.BossAnimator)
        {
            _data = data;
        }

        // 남은 연계를 끊고 추가 피격과 무관하게 종료 시각을 고정한다.
        protected override void OnEnter()
        {
            HasStaggered = true;
            _data.Attack.CancelSequence();
            _data.MovementStop.Stop();
            _endsAt = Time.time + _data.StaggerDuration;
            base.OnEnter();
        }

        // 교전이 유지된 채 그로기를 마쳤을 때만 공통 회복을 시작한다.
        protected override void OnExit()
        {
            base.OnExit();
            if (IsFinished && _data.Engagement.IsReady)
                _data.Attack.StartRecovery(Time.time);
        }
    }
}
