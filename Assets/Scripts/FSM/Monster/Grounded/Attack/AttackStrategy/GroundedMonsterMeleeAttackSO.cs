namespace ProjectRE
{
    using UnityEngine;

    /// <summary>공격 모션의 Animation Event에 맞춘 단발 근접 타격과 범위 표시.</summary>
    [CreateAssetMenu(fileName = "MonsterMeleeAttack", menuName = "ProjectRE/Monster/Attack/Melee")]
    public class GroundedMonsterMeleeAttackSO : GroundedMonsterMotionAttackSO
    {
        private AgentMeleeHitHandler2D _hitHandler;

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

        /// <summary>공격 모션의 타격 Event에서 설정 데이터 적용.</summary>
        public override void OnFrame(int intParameter)
        {
            if (Status == GroundedMonsterAttackStatus.Attacking)
                _hitHandler.PerformAttack(FirstHit);
        }

        /// <summary>모션 정리와 함께 범위 표시 해제.</summary>
        public override void End()
        {
            base.End();
            _hitHandler.ClearPreview();
        }
    }
}
