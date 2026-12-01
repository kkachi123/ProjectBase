namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>모션 중 돌진과 Event 단발 사각형 타격.</summary>
    [CreateAssetMenu(fileName = "FlyingFrameRushAttack", menuName = "ProjectRE/Monster/Flying Frame Rush")]
    public class FlyingFrameRushAttackSO : FlyingMonsterAttackSO, IAttackDataSource
    {
        private const AttackBoxOffsetMode OffsetMode = AttackBoxOffsetMode.RotateWithAttackDirection;

        public float Speed = 5f;
        private bool _moving;
        private bool _started;
        private bool _hitConsumed;
        private readonly HashSet<IDamageable> _hitTargets = new();

        string IAttackDataSource.AttackDataFieldName => nameof(Data);
        AttackBoxOffsetMode IAttackDataSource.BoxOffsetMode => OffsetMode;

        public override void Begin(Vector2 direction)
        {
            base.Begin(direction);
            _moving = false;
            _started = false;
            _hitConsumed = false;
            ShowRange();
        }

        public override void Execute(float deltaTime)
        {
            if (!_hitConsumed) ShowRange();
        }

        // 첫 Event 이동 시작, 두 번째 Event 타격.
        public override void OnFrame(int parameter)
        {
            if (parameter == 1 && !_started)
            {
                _started = true;
                Context.IgnoreTargetCollision(Context.Target);
                _moving = true;
            }
            if (parameter != 2 || _hitConsumed) return;
            _hitConsumed = true;
            _hitTargets.Clear();
            GetRange(out Vector2 center, out float angle);
            foreach (var target in Physics2D.OverlapBoxAll(center, Data.size, angle, Context.TargetMask))
            {
                if (!target.transform.IsChildOf(Context.Owner)
                    && target.TryGetComponent<IDamageable>(out var damageable) && _hitTargets.Add(damageable))
                    AgentAttackHitUtility2D.Apply(target, Data.damage, Context.Owner.position);
            }
            Context.Indicator.Hide();
        }

        public override void FixedExecute(float deltaTime)
        {
            if (!_moving) return;
            float step = Speed * deltaTime;
            float distance = Context.WallDistance(Direction, step);
            if (distance > 0f) Context.Move(Direction, distance);
            if (distance < step)
            {
                _moving = false;
                Context.Movement.Stop();
            }
        }

        private void GetRange(out Vector2 center, out float angle)
        {
            var pose = AttackBoxGeometry2D.GetPose(Context.Owner.position, Data.offset, Direction, OffsetMode);
            center = pose.Center;
            angle = pose.Angle;
        }

        private void ShowRange()
        {
            GetRange(out Vector2 center, out float angle);
            Context.Indicator.ShowBox(center, Data.size, angle);
        }

        public override void End()
        {
            _moving = false;
            base.End();
        }
    }
}
