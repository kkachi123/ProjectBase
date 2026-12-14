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
        private PlayerController _boundPlayer;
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
            _playerConnection = new AgentPlayerConnection(BindPlayer);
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

        /// <summary>기존 패턴을 취소한 뒤 새 Player를 전투 구역에 연결한다.</summary>
        private void BindPlayer(PlayerController player)
        {
            if (ReferenceEquals(player, _boundPlayer))
                return;

            _combat.Attack.CancelSequence();
            _boundPlayer = player;
            _combat.Encounter.BindPlayer(player);
        }

        protected override void Update()
        {
            // 상태 종료가 완료를 소비하기 전에 취소를 확정한다.
            if (_combat.Attack.HasSequence)
            {
                if (Health.IsDead.Value || !_combat.Encounter.HasLivingPlayer)
                    _combat.Attack.CancelSequence();
                else if (!_combat.Encounter.HasPlayerInArena)
                    _combat.Attack.LeaveArena(Time.time);
            }

            base.Update();
        }

        protected override void FixedUpdate()
        {
            // 점프처럼 접지 상태에 의존하는 전략을 갱신하기 전에 센서를 읽는다.
            _combat.RefreshSensors();
            if (!Health.IsDead.Value && _currentState is BossAttackState attack)
                attack.FixedExecute(Time.fixedDeltaTime);
        }

        /// <summary>Player 연결과 현재 전투 상태를 해제해 공격과 이동을 정리한다.</summary>
        private void OnDisable()
        {
            if (_combat == null)
                return;

            _playerConnection.Disconnect();
            BindPlayer(null);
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
