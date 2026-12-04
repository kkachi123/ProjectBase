namespace ProjectRE
{
    using UnityEngine;

    /// <summary>장착된 전투 구성의 FSM 실행과 종료 수명.</summary>
    public sealed class BossController : AgentController
    {
        [SerializeField] private BossCombatSetup _combatSetup;

        private BossCombatRuntime _combat;
        private AgentDamageFlash _damageFlash;

        protected override void Awake()
        {
            base.Awake();
            _damageFlash = GetComponentInChildren<AgentDamageFlash>(true);
        }

        protected override void Start()
        {
            _combat = _combatSetup.Build(Health, this);
            _states = _combat.States;
            base.Start();
            Activate();
        }

        private void OnEnable()
        {
            if (_combat != null)
                Activate();
        }

        private void Activate()
        {
            _combat.Encounter.BindPlayer(ScenePlayerManager.Instance?.Player);
            if (_damageFlash != null)
                _damageFlash.enabled = true;

            _combat.DeathAnimation.SetDeath(false);
            ChangeState(Health.IsDead.Value ? typeof(DeathState) : _combat.InitialState);
        }

        protected override void FixedUpdate()
        {
            _combat?.RefreshSensors?.Invoke();
            if (!Health.IsDead.Value && _currentState is BossAttackState attack)
                attack.FixedExecute(Time.fixedDeltaTime);
        }

        public override void OnAnimationEvent(AnimEventType type, int intParameter = 0)
        {
            if (type == AnimEventType.End)
            {
                DispatchAnimationEnd();
                return;
            }

            if (type != AnimEventType.OnFrame || _currentState == null)
                return;

            // 중단된 모션의 늦은 종료 신호는 시작 State가 일치할 때만 소비한다.
            var endState = _combatSetup.ResolveEndCue(intParameter);
            if (endState != null)
            {
                if (endState.IsInstanceOfType(_currentState))
                    DispatchAnimationEnd();
                return;
            }

            if (!Health.IsDead.Value && _currentState is BossAttackState)
                base.OnAnimationEvent(type, intParameter);
        }

        private void DispatchAnimationEnd()
        {
            if (_currentState is DeathState || (_currentState is HitState && !Health.IsDead.Value))
                base.OnAnimationEvent(AnimEventType.End);
        }

        public override void OnDeathFinished() => Destroy(gameObject);

        private void OnDisable()
        {
            if (_combat == null)
                return;

            ExitCurrentState();
            _combat.MovementStop.Stop();
            if (_damageFlash != null)
                _damageFlash.enabled = false;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _combat?.Attack.Dispose();
        }
    }
}
