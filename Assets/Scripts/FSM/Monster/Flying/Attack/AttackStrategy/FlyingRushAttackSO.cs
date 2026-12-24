namespace ProjectRE
{
    using UnityEngine;

    /// <summary>준비 Event 뒤 벽이나 최대 거리까지 돌진하며 처음 닿은 대상에게 한 번 피해를 준다.</summary>
    public abstract class FlyingRushAttackSO : FlyingMonsterAttackSO
    {
        public float Speed = 8f;
        [Tooltip("돌진을 시작한 뒤 이동할 수 있는 최대 거리입니다. 벽에 막히면 먼저 멈춥니다.")]
        public float Distance = 3f;
        [Tooltip("몸통 중심을 따라 피해 대상을 찾는 원형 캐스트의 반지름입니다.")]
        public float HitRadius = 0.3f;
        private float _remaining;
        private bool _rushing;
        private bool _started;
        private bool _finished;
        private bool _hitConsumed;

        /// <summary>피해를 준 대상 앞에서 돌진을 끝내는지 여부.</summary>
        protected abstract bool StopsOnHit { get; }

        /// <summary>지형에 막혔을 때 방향을 바꿔 돌진을 이어 가면 true.</summary>
        protected virtual bool TryContinueWhenBlocked() => false;

        public override void Begin(Vector2 direction)
        {
            base.Begin(direction);
            _remaining = Distance;
            _rushing = false;
            _started = false;
            _finished = false;
            _hitConsumed = false;
        }

        // 준비 Clip Event에서 돌진 시작.
        public override void OnFrame(int parameter)
        {
            if (parameter != 1 || _started) return;
            _started = true;
            Context.IgnoreTargetCollision(Context.Target);
            _rushing = true;
            Context.Animator.SetAttackPhase(1);
        }

        public override void FixedExecute(float deltaTime)
        {
            if (!_rushing) return;
            float step = Mathf.Min(Speed * deltaTime, _remaining);
            float wallDistance = Context.WallDistance(Direction, step);
            RaycastHit2D target = Context.FindTarget(Direction, step, HitRadius);
            bool hitTarget = !_hitConsumed && target.collider != null && target.distance <= wallDistance;
            bool stopsAtTarget = hitTarget && StopsOnHit;
            float move = stopsAtTarget ? target.distance : wallDistance;
            if (move > 0f) Context.Move(Direction, move);
            _remaining -= move;
            if (hitTarget)
            {
                _hitConsumed = true;
                AgentAttackHitUtility2D.Apply(target.collider, Hits[0].damage, Context.Owner.position);
            }
            bool blocked = wallDistance < step && !TryContinueWhenBlocked();
            if (stopsAtTarget || blocked || _remaining <= 0.001f)
            {
                _rushing = false;
                _finished = true;
                Context.Movement.Stop();
                Context.Animator.SetAttackPhase(2);
            }
        }

        public override void OnAnimationEnd()
        {
            if (_finished) base.OnAnimationEnd();
        }

        public override void End()
        {
            _rushing = false;
            base.End();
        }
    }
}
