namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Prefab의 전투 구성에서 상태를 받아 보스 FSM과 이벤트 전달을 실행한다.</summary>
    public sealed class BossController : AgentController
    {
        [Header("Data Assets")]
        [SerializeField] private AgentStatData _statData;
        [SerializeField] private BossCombatSetup _combatSetup;
        protected override AgentStatData StatData => _statData;

        private BossCombatRuntime _combat;
        private AgentDamageFlash _damageFlash;

        protected override void Awake()
        {
            base.Awake();
            _damageFlash = GetComponentInChildren<AgentDamageFlash>(true);
        }

        protected override void Start()
        {
            // 최초 한 번 조립한 상태와 실행 SO를 재활성화 시에도 사용한다.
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
            // 점프처럼 접지 상태에 의존하는 전략을 갱신하기 전에 센서를 읽는다.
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

            // Hit 종료 Cue가 늦게 도착해 현재 Death State를 끝내는 일을 막는다.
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
