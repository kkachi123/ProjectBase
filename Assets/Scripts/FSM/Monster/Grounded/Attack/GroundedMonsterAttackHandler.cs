namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    /// <summary>지상 공격 장착·실행과 정상 종료 간격 적용.</summary>
    [DisallowMultipleComponent]
    public class GroundedMonsterAttackHandler : MonsterAttackHandler<GroundedMonsterAttackSO>
    {
        [Serializable]
        public struct AttackDefinition
        {
            public int AnimatorAttackType;
            public GroundedMonsterAttackSO Attack;
        }

        [SerializeField] private AttackDefinition[] _attackDefinitions = Array.Empty<AttackDefinition>();
        protected override IEnumerable<GroundedMonsterAttackSO> AttackSources => _attackDefinitions.Select(definition => definition.Attack);

        private readonly AttackCooldown _cooldown = new();
        private GroundedMonsterTargetHandler _target;
        public GroundedMonsterAttackStatus Status => ActiveAttack.Status;

        /// <summary>장착 SO를 개체별로 복제·주입. 재활성화 때 재생성하지 않음.</summary>
        public void Initialize(GroundedMotor2D motor, GroundedMovementHandler2D movement,
            GroundedMonsterTargetHandler target, GroundedMonsterAnimator animator, AgentMeleeHitHandler2D hitHandler, float arrivalDistance)
        {
            _target = target;
            var context = new GroundedMonsterAttackContext(motor, movement, target, animator, hitHandler, arrivalDistance);
            foreach (AttackDefinition definition in _attackDefinitions)
            {
                var strategy = RegisterSelectableAttack(definition.Attack, definition.AnimatorAttackType, _cooldown);
                strategy.Initialize(context, definition.AnimatorAttackType);
            }
        }

        /// <summary>Chase의 정지 거리 판정에 사용한다. 실제 공격 예약은 간격을 별도로 확인한다.</summary>
        public bool IsInAttackRange(float deltaX) => HasAttackInRange(Mathf.Abs(deltaX));

        public bool TryPrepareAttack() =>
            _target.HasValidTarget && TryPrepareAttack(Mathf.Abs(_target.DeltaX), Time.time);

        protected override void OnBeginAttack(EquippedAttack attack) => attack.Attack.Begin();

        /// <summary>실제 정상 종료 한 번에만 다음 공격 가능 시각 기록.</summary>
        public override void OnAnimationEnd()
        {
            if (ActiveAttack.Status != GroundedMonsterAttackStatus.Attacking)
                return;
            base.OnAnimationEnd();
            if (ActiveAttack.Status == GroundedMonsterAttackStatus.Completed)
                StartCooldown(_cooldown, ActiveAttack.AttackInterval, Time.time);
        }
    }
}
