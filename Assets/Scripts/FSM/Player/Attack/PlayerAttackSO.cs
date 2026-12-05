namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>Player 공격 수치·실행 계약. 원본은 설정, 복제본은 개체별 실행에 사용.</summary>
    public abstract class PlayerAttackSO : AgentAttackSO, IAttackDataSource
    {
        [Tooltip("지상 콤보는 Clip Event의 단계 1부터 배열 순서대로 읽습니다. 공중 공격은 첫 항목을 사용합니다.")]
        [SerializeField] private AttackData[] _attacks = Array.Empty<AttackData>();
        string IAttackDataSource.AttackDataFieldName => nameof(_attacks);
        AttackBoxOffsetMode IAttackDataSource.BoxOffsetMode => AttackBoxOffsetMode.MirrorHorizontal;

        /// <summary>공격 단계별 데이터 조회.</summary>
        public IReadOnlyList<AttackData> Attacks => _attacks;
        /// <summary>State 진입 비용에 쓰는 첫 공격 단계. 후속 콤보 타격은 해당 단계의 데이터를 읽는다.</summary>
        public AttackData StartData => _attacks[0];

        /// <summary>복제본에 실행 의존성 주입. 사용하는 참조만 구현별 보관.</summary>
        public abstract void Initialize(GroundedMotor2D motor, IAgentCombatInput combatInput,
            IComboAnimation animator, AgentMeleeHitHandler2D hitHandler);
        public abstract void Begin();
        public abstract void OnAttackFrame(int attackStep);
        public abstract void End();
    }
}
