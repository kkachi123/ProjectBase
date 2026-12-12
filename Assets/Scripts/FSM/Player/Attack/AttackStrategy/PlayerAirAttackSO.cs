namespace ProjectRE
{
    using UnityEngine;

    /// <summary>이동·중력을 유지하며 각 타격 Event에 공중 공격 적용. 공중에 있는 동안 한 번만 쓴다.</summary>
    [CreateAssetMenu(fileName = "PlayerAirAttack", menuName = "ProjectRE/Player/Attack/Air")]
    public class PlayerAirAttackSO : PlayerAttackSO
    {
        private AgentMeleeHitHandler2D _hitHandler;
        private bool _usedInAir;

        public override bool CanStart => !_usedInAir;

        public override void Initialize(PlayerAttackContext context)
        {
            _hitHandler = context.HitHandler;
            // 착지하면 다시 쓸 수 있다. 감지기는 같은 Player에 있어 함께 사라진다.
            context.GroundDetector.OnGroundedChanged += grounded =>
            {
                if (grounded)
                    _usedInAir = false;
            };
        }

        public override void Begin() => _usedInAir = true;

        /// <summary>단계 인자와 무관하게 첫 데이터로 모든 공중 타격 처리.</summary>
        public override void OnAttackFrame(int attackStep)
        {
            var hit = FirstHit;
            _hitHandler.SetPreviewData(hit);
            _hitHandler.PerformAttack(hit);
        }

        /// <summary>공격 종료·중단 시 범위 표시 정리.</summary>
        public override void End() => _hitHandler.ClearPreview();
    }
}
