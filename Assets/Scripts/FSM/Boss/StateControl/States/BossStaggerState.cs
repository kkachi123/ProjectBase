namespace ProjectRE
{
    using UnityEngine;

    /// <summary>개체당 한 번 공격과 연계를 끊고, 바닥에서 지정 시간 동안 피격 자세를 유지한다.</summary>
    internal sealed class BossStaggerState : HitState
    {
        private readonly BossStateData _data;
        private float _endsAt;

        internal bool HasStaggered { get; private set; }
        internal bool IsFinished => Time.time >= _endsAt;

        // 보스 공용 피격 모션과 그로기 실행에 필요한 전투 구성을 연결한다.
        internal BossStaggerState(BossStateData data) : base(data.Animator)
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

        // 공중에서 끊기면 바닥에 닿은 때부터 시간을 재어 반격할 시간을 지킨다.
        protected override void OnExecute(float deltaTime)
        {
            if (!_data.IsOnFloor())
                _endsAt = Time.time + _data.StaggerDuration;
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
