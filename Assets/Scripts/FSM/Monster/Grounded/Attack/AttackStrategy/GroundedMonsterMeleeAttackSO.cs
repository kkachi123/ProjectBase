namespace ProjectRE
{
    using UnityEngine;

    /// <summary>공격 모션의 Animation Event에 맞춘 근접 타격과 범위 표시. Event 번호가 타격 항목의 순서다.</summary>
    [CreateAssetMenu(fileName = "MonsterMeleeAttack", menuName = "ProjectRE/Monster/Attack/Melee")]
    public class GroundedMonsterMeleeAttackSO : GroundedMonsterMotionAttackSO, IAttackBoxSource
    {
        private AgentMeleeHitHandler2D _hitHandler;

        AttackBoxOffsetMode IAttackBoxSource.BoxOffsetMode => AttackBoxOffsetMode.MirrorHorizontal;

        public override void Initialize(GroundedMonsterAttackContext context, int animatorAttackType)
        {
            base.Initialize(context, animatorAttackType);
            _hitHandler = context.HitHandler;
        }

        /// <summary>공격 모션과 함께 범위 표시 시작.</summary>
        public override void Begin()
        {
            base.Begin();
            _hitHandler.SetPreviewData(FirstHit);
        }

        /// <summary>공격 모션의 타격 Event 번호에 해당하는 항목으로 타격.</summary>
        public override void OnFrame(int intParameter)
        {
            if (Status != GroundedMonsterAttackStatus.Attacking)
                return;

            _hitHandler.SetPreviewData(Hits[intParameter]);
            _hitHandler.PerformAttack(Hits[intParameter]);
        }

        /// <summary>모션 정리와 함께 범위 표시 해제.</summary>
        public override void End()
        {
            base.End();
            _hitHandler.ClearPreview();
        }
    }
}
