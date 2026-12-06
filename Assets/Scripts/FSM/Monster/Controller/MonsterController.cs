namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>Setup이 조립한 몬스터 FSM의 대상 연결, 실행과 종료를 관리한다.</summary>
    [DisallowMultipleComponent]
    public sealed class MonsterController : AgentController
    {
        [Header("Data Assets")]
        [SerializeField] private AgentStatData _statData;
        [SerializeField] private MonsterSetup _setup;
        protected override AgentStatData StatData => _statData;

        private MonsterRuntime _runtime;
        private MonsterPlayerConnection _playerConnection;

        protected override void Awake()
        {
            base.Awake();
            _setup.Prepare();
        }

        protected override void Start()
        {
            _runtime = _setup.Build(Health, this);
            _states = _runtime.States;
            base.Start();
            _playerConnection = new MonsterPlayerConnection(BindPlayer);
            _playerConnection.Connect();
            ChangeState(Health.IsDead.Value ? typeof(DeathState) : _runtime.PatrolWaitState);
        }

        private void OnEnable()
        {
            // 최초 시작 이후에는 최신 Player를 기준으로 행동을 다시 고른다.
            if (_playerConnection == null)
                return;

            _playerConnection.Connect();
            Type aliveState = _runtime.Target.HasValidTarget ? _runtime.ChaseState : _runtime.PatrolWaitState;
            ChangeState(Health.IsDead.Value ? typeof(DeathState) : aliveState);
        }

        protected override void Update()
        {
            // State의 추적·상실 판단에 이번 프레임의 감지 결과를 사용한다.
            if (Health.IsDead.Value)
                _runtime.Target.Clear();
            else
                _runtime.Target.Refresh();

            base.Update();
            _setup.AfterStateUpdate(_currentState, Health.IsDead.Value);
        }

        protected override void FixedUpdate() => _setup.FixedTick(_currentState, Health.IsDead.Value);

        private void OnDisable()
        {
            if (_playerConnection != null)
            {
                _playerConnection.Disconnect();
                ExitCurrentState();
                _runtime.Movement.Stop();
                _runtime.Target.Clear();
            }
            _setup.ClearPendingMotion();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _runtime?.Attack.Dispose();
        }

        private void BindPlayer(PlayerController player)
        {
            if (player == null)
            {
                _runtime.Target.Clear();
                return;
            }

            _runtime.Target.BindPlayer(player.Health, player.GetComponent<Collider2D>());
        }

        public override void OnAnimationEvent(AnimEventType type, int intParameter = 0)
        {
            // 공격 모션 종료는 전략에 전달한다. 피격·사망 종료는 AgentController에서 처리한다.
            if (type == AnimEventType.End && _currentState is IMonsterAttackAnimationEnd attackState)
            {
                attackState.OnAnimationEnd();
                return;
            }

            base.OnAnimationEvent(type, intParameter);
        }

        public override void OnDeathFinished() => Destroy(gameObject);
    }
}
