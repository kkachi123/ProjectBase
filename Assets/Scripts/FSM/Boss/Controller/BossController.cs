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
        private AgentPlayerConnection _playerConnection;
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
            _playerConnection = new AgentPlayerConnection(_combat.Encounter.BindPlayer);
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
            _playerConnection.Connect();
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

        private void OnDisable()
        {
            if (_combat == null)
                return;

            _playerConnection.Disconnect();
            _combat.Attack.CancelFollowUp();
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
