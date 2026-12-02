namespace ProjectRE
{
    using UnityEngine;

    /// <summary>공격 후 고정 방향으로 후퇴.</summary>
    public class FlyingRetreatState : AgentStateBase
    {
        private readonly FlyingMonsterStateData _data;
        private Vector2 _direction;
        private Vector2 _start;
        private float _elapsed;
        public bool Finished { get; private set; }

        public FlyingRetreatState(FlyingMonsterStateData data) => _data = data;

        protected override void OnEnter()
        {
            _start = _data.Owner.position;
            _direction = (_start - (Vector2)_data.Target.Root.position).normalized;
            if (_direction == Vector2.zero)
                _direction = _data.Owner.localScale.x >= 0f ? Vector2.left : Vector2.right;
            _elapsed = 0f;
            Finished = false;
        }

        protected override void OnExecute(float deltaTime) { }

        // 이동 거리·시간·벽에 따라 후퇴 종료.
        public void FixedExecute(float deltaTime)
        {
            if (Finished)
            {
                _data.MovementHandler.Stop();
                return;
            }
            float remaining = _data.Behavior.RetreatDistance - Vector2.Dot((Vector2)_data.Owner.position - _start, _direction);
            float step = Mathf.Min(_data.Behavior.RetreatSpeed * deltaTime, Mathf.Max(0f, remaining));
            float wallDistance = _data.Attack.WallDistance(_direction, step);
            _elapsed += deltaTime;
            if (step <= 0.001f || _elapsed >= _data.Behavior.RetreatMaxTime)
            {
                _data.MovementHandler.Stop();
                Finished = true;
                return;
            }
            _data.MovementHandler.HandleMove(_direction, wallDistance / deltaTime);
            if (wallDistance < step || step >= remaining - 0.001f) Finished = true;
        }

        protected override void OnExit()
        {
            _data.MovementHandler.Stop();
            // 후퇴가 완료되거나 중단되는 시점부터 공격 간격을 적용한다.
            _data.Attack.StartCooldown();
        }
    }
}
