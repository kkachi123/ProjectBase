namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지상 콤보 단계별 수치와 입력 구독·타격 실행. 공격이 끝나도 유지 시간 안에는 다음 타부터 잇는다.</summary>
    [CreateAssetMenu(fileName = "PlayerGroundComboAttack", menuName = "ProjectRE/Player/Attack/Ground Combo")]
    public class PlayerGroundComboAttackSO : PlayerAttackSO
    {
        [Tooltip("공격이 끝난 뒤 이 시간(초) 안에 다시 공격하면 다음 타부터 시작합니다. 지나면 1타부터 시작합니다.")]
        [SerializeField, Min(0f)] private float _comboKeepTime = 0.35f;

        [Tooltip("마지막 타를 여는 능력입니다. 해금 전에는 그 앞 타까지만 이어집니다.")]
        [SerializeField] private AbilityDefinition _finisherAbility;

        private GroundedMotor2D _motor;
        private IAgentCombatInput _combatInput;
        private IComboAnimation _animator;
        private AgentMeleeHitHandler2D _hitHandler;
        private IAbilityQuery _abilities;
        private int _lastStep;
        private float _endedTime;

        public override void Initialize(PlayerAttackContext context)
        {
            _motor = context.Motor;
            _combatInput = context.CombatInput;
            _animator = context.Animator;
            _hitHandler = context.HitHandler;
            _abilities = context.Abilities;
        }

        /// <summary>시작할 타 선택, 수평 이동 정지 및 공격 중 콤보 입력 구독.</summary>
        public override void Begin()
        {
            bool isFinisherUnlocked = _abilities.IsUnlocked(_finisherAbility);
            int maxStep = isFinisherUnlocked ? Hits.Count : Hits.Count - 1;
            bool canContinue = _lastStep < maxStep && Time.time <= _endedTime + _comboKeepTime;
            int startStep = canContinue ? _lastStep + 1 : 1;
            // 타격 전에 끊기면 같은 타부터 다시 잇는다.
            _lastStep = startStep - 1;
            _animator.SetComboStep(startStep);
            _animator.SetFinisherUnlocked(isFinisherUnlocked);

            _motor.StopHorizontal();
            _combatInput.OnAttackRequested += HandleComboInput;
        }

        /// <summary>Animation Event가 1부터 센 단계로 보내는 타격.</summary>
        public override void OnAttackFrame(int attackStep)
        {
            _lastStep = attackStep;
            AttackHitData hit = Hits[attackStep - 1];
            _hitHandler.SetPreviewData(hit);
            _hitHandler.PerformAttack(hit);
        }

        /// <summary>콤보 입력·미소비 Trigger·범위 표시 정리.</summary>
        public override void End()
        {
            _endedTime = Time.time;
            _combatInput.OnAttackRequested -= HandleComboInput;
            _hitHandler.ClearPreview();
            _animator.ResetComboTrigger();
        }

        // 공격 중 입력한 다음 콤보의 수락과 순서는 Animator에서 결정.
        private void HandleComboInput() => _animator.SetComboTrigger();
    }
}
