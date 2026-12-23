namespace ProjectRE
{
    using UnityEngine;

    /// <summary>한쪽 장벽에서 반대쪽까지 균등한 도약으로 횡단한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Bounce Attack")]
    public sealed class GroundedBossBounceAttackSO : GroundedBossLeapAttackSO
    {
        [SerializeField, Range(2, 4)] private int _bounceCount = 3;
        [SerializeField, Min(0f)] private float _landingPause = 0.2f;

        private float _startX;
        private float _endX;
        private int _step;

        // 시작 벽으로 가는 준비 도약만 이동 착지로 끝낸다.
        protected override bool IsTravelLeap => _step == 0;

        // 시작 벽을 무작위로 고르고 이미 벽에 붙어 있으면 준비 도약을 생략한다.
        protected override void PrepareLeap()
        {
            bool fromLeft = Random.value < 0.5f;
            _startX = fromLeft ? Encounter.MinX : Encounter.MaxX;
            _endX = fromLeft ? Encounter.MaxX : Encounter.MinX;
            _step = Mathf.Abs(Encounter.transform.position.x - _startX) <= Physics2D.defaultContactOffset * 2f ? 1 : 0;
        }

        // 준비 도약 뒤에는 횟수에 반비례하는 높이로 같은 간격을 이동한다.
        protected override void StartLeap()
        {
            float goal = Mathf.Lerp(_startX, _endX, (float)_step / _bounceCount);
            float impulse = _step == 0 ? JumpImpulse : JumpImpulse * Mathf.Sqrt(3f / _bounceCount);
            Launch(goal, impulse);
        }

        // 준비 착지는 건너뛰고 마지막 착지에서만 모션 종료를 기다린다.
        protected override void OnLanded()
        {
            if (!IsTravelLeap)
                StrikeOnLanding();

            if (_step < _bounceCount)
            {
                _step++;
                WaitForNextLeap(_landingPause);
            }
        }
    }
}
