namespace ProjectRE
{
    using UnityEngine;

    /// <summary>준비 Event 뒤 대상 앞까지 돌진하고, 멈춘 자리에서 근접 타격으로 끝낸다.</summary>
    /// <remarks>벽, 낭떠러지, 최대 거리에 먼저 닿으면 그 자리에서 마무리한다. 돌진하는 몸은 피해를 주지 않는다.</remarks>
    [CreateAssetMenu(fileName = "MonsterRushAttack", menuName = "ProjectRE/Monster/Attack/Rush")]
    public class GroundedMonsterRushAttackSO : GroundedMonsterMeleeAttackSO
    {
        // 준비 Clip의 마지막 Event 번호. 0번은 마무리 타격이 쓴다.
        private const int RushStartFrame = 1;

        [Tooltip("돌진 속도(유닛/초)입니다.")]
        public float RushSpeed = 11f;
        [Tooltip("돌진으로 이동할 수 있는 최대 거리입니다.")]
        public float RushDistance = 7f;
        [Tooltip("대상과의 수평 거리가 이 값 이하가 되면 돌진을 멈추고 벱니다.")]
        public float StopDistance = 2.2f;

        private GroundedMovementHandler2D _movement;
        private float _direction;
        private float _startX;
        private bool _isRushing;

        public override void Initialize(GroundedMonsterAttackContext context, int animatorAttackType)
        {
            base.Initialize(context, animatorAttackType);
            _movement = context.Movement;
        }

        /// <summary>대상 쪽으로 방향을 고정하고 준비 모션 시작.</summary>
        public override void Begin()
        {
            _direction = Mathf.Sign(Target.DeltaX);
            base.Begin();
        }

        public override void OnFrame(int intParameter)
        {
            if (intParameter != RushStartFrame)
            {
                base.OnFrame(intParameter);
                return;
            }

            _isRushing = true;
            _startX = Motor.transform.position.x;
            Animator.SetAttackPhase(1);
        }

        public override void Execute(float deltaTime)
        {
            if (!_isRushing)
                return;

            bool isFinished = HasReachedTarget() || Mathf.Abs(Motor.transform.position.x - _startX) >= RushDistance
                || !_movement.Move(new Vector2(_direction, 0f), RushSpeed);
            if (!isFinished)
                return;

            _isRushing = false;
            Motor.StopHorizontal();
            Animator.SetAttackPhase(2);
        }

        // 돌진 중 대상을 놓치면 Root가 비므로 남은 거리까지 달린다.
        private bool HasReachedTarget() => Target.Root != null && Target.DeltaX * _direction <= StopDistance;

        /// <summary>돌진 도중 중단돼도 단계 값까지 정리.</summary>
        public override void End()
        {
            _isRushing = false;
            base.End();
            Animator.SetAttackPhase(0);
        }
    }
}
