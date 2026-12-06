namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지정된 모션 구간에서 일정 간격으로 사각형 타격을 판정한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Howling")]
    public sealed class GroundedBossHowlingSO : GroundedBossBoxAttackSO
    {
        [SerializeField, Tooltip("포효 타격 구간을 여는 Animation Event의 정수 인자입니다.")]
        private int _startCue = 7;
        [SerializeField, Tooltip("포효 타격 구간을 닫는 Animation Event의 정수 인자입니다.")]
        private int _stopCue = 8;
        [SerializeField, Tooltip("회복으로 넘어가는 Animation Event의 정수 인자입니다.")]
        private int _completeCue = 9;
        [SerializeField, Min(0.01f), Tooltip("포효 중 사각형 타격을 다시 검사하기까지의 시간입니다.")]
        private float _hitInterval = 0.55f;

        private enum DamageWindow { Waiting, Active, Closed }

        private DamageWindow _window;
        private float _nextHitAt;

        protected override void OnPrepare() => _window = DamageWindow.Waiting;

        public override void OnFrame(int cue)
        {
            if (IsComplete)
                return;

            if (cue == _startCue && _window == DamageWindow.Waiting)
            {
                _window = DamageWindow.Active;
                _nextHitAt = Time.fixedTime;
            }
            else if (cue == _stopCue)
                _window = DamageWindow.Closed;
            else if (cue == _completeCue)
                TryComplete();
        }

        public override void FixedExecute(float deltaTime)
        {
            if (_window != DamageWindow.Active || IsComplete || Time.fixedTime < _nextHitAt)
                return;

            _nextHitAt = Time.fixedTime + _hitInterval;
            ApplyHit();
        }

        public override void End()
        {
            _window = DamageWindow.Closed;
            base.End();
        }
    }
}
