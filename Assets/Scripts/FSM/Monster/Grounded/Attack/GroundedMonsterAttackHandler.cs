namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>지상 공격 장착·실행과 정상 종료 간격 적용.</summary>
    [DisallowMultipleComponent]
    public class GroundedMonsterAttackHandler : MonsterAttackHandler<GroundedMonsterAttackSO>, IAttackLoadoutSource
    {
        [Serializable]
        public struct AttackDefinition
        {
            public int AnimatorAttackType;
            public GroundedMonsterAttackSO Attack;
        }

        [SerializeField] private AttackDefinition[] _attackDefinitions = Array.Empty<AttackDefinition>();
        /// <summary>Combat Editor의 장착 공격 원본 SO 조회.</summary>
        // 장착된 공격 원본 조회.
        IEnumerable<(ScriptableObject Asset, string Label)> IAttackLoadoutSource.GetEquippedAttacks()
        {
            foreach (AttackDefinition definition in _attackDefinitions)
                if (definition.Attack != null)
                    yield return (definition.Attack, definition.Attack.name);
        }

        private GroundedMonsterTargetHandler _target;
        public GroundedMonsterAttackStatus Status => ActiveAttack.Status;

        /// <summary>장착 SO를 개체별로 복제·주입. 재활성화 때 재생성하지 않음.</summary>
        public void Initialize(GroundedMotor2D motor, GroundedMovementHandler2D movement,
            GroundedMonsterTargetHandler target, GroundedMonsterAnimator animator, AgentMeleeHitHandler2D hitHandler, float arrivalDistance)
        {
            _target = target;
            foreach (AttackDefinition definition in _attackDefinitions)
            {
                GroundedMonsterAttackSO strategy = CreateRuntimeAttack(definition.Attack);
                strategy.Initialize(motor, movement, target, animator, hitHandler, arrivalDistance, definition.AnimatorAttackType);
                RegisterAttack(strategy);
            }
        }

        /// <summary>Chase에서 사용할 장착 공격 중 하나 이상의 거리 충족 여부.</summary>
        public bool IsInAttackRange(float deltaX) => HasAttackInRange(Mathf.Abs(deltaX));

        protected override bool TryGetTargetDistance(out float distance)
        {
            bool hasTarget = _target.HasValidTarget;
            distance = hasTarget ? Mathf.Abs(_target.DeltaX) : 0f;
            return hasTarget;
        }

        protected override float GetAttackDistance(GroundedMonsterAttackSO attack) => attack.AttackDistance;

        /// <summary>이전 공격 Exit 후 예약된 전략을 현재 실행으로 승격.</summary>
        public void BeginAttack()
        {
            ActivatePreparedAttack();
            ActiveAttack.Begin();
        }

        public void Execute(float deltaTime) => ActiveAttack.Execute(deltaTime);
        public void OnAttackFrame(int intParameter) => ActiveAttack.OnAttackFrame(intParameter);

        /// <summary>실제 정상 종료 한 번에만 다음 공격 가능 시각 기록.</summary>
        public void OnAnimationEnd()
        {
            if (ActiveAttack.Status != GroundedMonsterAttackStatus.Attacking)
                return;
            ActiveAttack.OnAnimationEnd();
            if (ActiveAttack.Status == GroundedMonsterAttackStatus.Completed)
                StartCooldown(ActiveAttack.AttackInterval);
        }

        /// <summary>현재 실행만 정리. 재진입용 다음 선택은 유지.</summary>
        public void EndAttack()
        {
            ActiveAttack.End();
            ClearActiveAttack();
        }

        protected override void ClearRuntimeReferences()
        {
            base.ClearRuntimeReferences();
            _target = null;
        }
    }
}
