namespace ProjectRE
{
    using UnityEngine;

    /// <summary>돌진 구간의 첫 타격·벽·거리 종료.</summary>
    [CreateAssetMenu(fileName = "FlyingContinuousRushAttack", menuName = "ProjectRE/Monster/Flying Continuous Rush")]
    public class FlyingContinuousRushAttackSO : FlyingMonsterAttackSO
    {
        public float Speed = 8f;
        [Tooltip("돌진을 시작한 뒤 이동할 수 있는 최대 거리입니다. 벽이나 첫 피해 대상에 닿으면 먼저 멈춥니다.")]
        public float Distance = 3f;
        [Tooltip("몸통 중심을 따라 피해 대상을 찾는 원형 캐스트의 반지름입니다.")]
        public float HitRadius = 0.3f;
        private float _remaining;
        private bool _rushing;
        private bool _started;
        private bool _finished;

        public override void Begin(Vector2 direction)
        {
            base.Begin(direction);
            _remaining = Distance;
            _rushing = false;
            _started = false;
            _finished = false;
            Vector2 start = Context.Collider.bounds.center;
            float shown = Context.WallDistance(direction, Distance);
            Context.Indicator.ShowCorridor(start, start + direction * shown, HitRadius);
        }

        // 준비 Clip Event에서 돌진 시작.
        public override void OnFrame(int parameter)
        {
            if (parameter != 1 || _started) return;
            _started = true;
            Context.IgnoreTargetCollision(Context.Target);
            _rushing = true;
            Context.Animator.SetAttackPhase(1);
            Context.Indicator.Hide();
        }

        public override void FixedExecute(float deltaTime)
        {
            if (!_rushing) return;
            float step = Mathf.Min(Speed * deltaTime, _remaining);
            float wallDistance = Context.WallDistance(Direction, step);
            RaycastHit2D target = Context.FindTarget(Direction, step, HitRadius);
            bool hitTarget = target.collider != null && target.distance <= wallDistance;
            float move = hitTarget ? target.distance : wallDistance;
            if (move > 0f) Context.Move(Direction, move);
            _remaining -= move;
            if (hitTarget && FirstHit is AttackHitData hit)
                AgentAttackHitUtility2D.Apply(target.collider, hit.damage, Context.Owner.position);
            if (hitTarget || wallDistance < step || _remaining <= 0.001f)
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
