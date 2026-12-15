namespace ProjectRE
{
    using System;

    /// <summary>적 공격 슬롯의 복제·예약·실행을 관리한다.</summary>
    public abstract class EnemyAttackHandler<TAttack> : AgentAttackHandler, IEnemyAttackEvents where TAttack : EnemyAttackSO
    {
        protected sealed class EquippedAttack
        {
            public TAttack Attack { get; }
            public int AnimatorAttackType { get; }
            /// <summary>개체별 실행 SO와 Animator 타입을 한 슬롯으로 묶는다.</summary>
            public EquippedAttack(TAttack attack, int animatorAttackType)
            {
                Attack = attack;
                AnimatorAttackType = animatorAttackType;
            }
        }

        private EquippedAttack _prepared;
        private EquippedAttack _active;

        public event Action<EnemyAttackSO> AttackBegan;

        protected TAttack ActiveAttack => _active.Attack;

        /// <summary>원본 SO를 복제해 공통 실행 슬롯을 만든다.</summary>
        protected EquippedAttack RegisterAttackSlot(TAttack source, int animatorAttackType) =>
            new EquippedAttack(CreateRuntimeAttack(source), animatorAttackType);

        /// <summary>다음 Attack State가 시작할 슬롯을 예약한다.</summary>
        protected void PrepareAttack(EquippedAttack attack) => _prepared = attack;
        /// <summary>아직 시작하지 않은 공격 예약을 비운다.</summary>
        protected void ClearPreparedAttack() => _prepared = null;

        /// <summary>이전 State가 종료된 뒤 새 Attack State 진입 시 예약한 전략을 실행으로 옮긴다.</summary>
        public void BeginAttack()
        {
            _active = _prepared;
            _prepared = null;
            OnBeginAttack(_active);
            AttackBegan?.Invoke(_active.Attack);
        }

        protected abstract void OnBeginAttack(EquippedAttack attack);

        public void Execute(float deltaTime) => ActiveAttack.Execute(deltaTime);
        public void FixedExecute(float deltaTime) => ActiveAttack.FixedExecute(deltaTime);
        public void OnFrame(int parameter) => ActiveAttack.OnFrame(parameter);
        public virtual void OnAnimationEnd() => ActiveAttack.OnAnimationEnd();

        /// <summary>현재 실행만 정리한다. Attack → Attack 전이에서 먼저 잡은 예약을 유지한다.</summary>
        public void EndAttack()
        {
            OnEndAttack(_active);
            ActiveAttack.End();
            _active = null;
        }

        protected virtual void OnEndAttack(EquippedAttack attack) { }

        /// <summary>해제된 공격의 예약과 실행 슬롯 참조를 비운다.</summary>
        protected override void ClearRuntimeReferences()
        {
            _prepared = null;
            _active = null;
        }
    }
}
