namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>지상·비행 몬스터가 공유하는 Player 연결, 대상 갱신, State 종료 흐름.</summary>
    public abstract class MonsterController : AgentController
    {
        [Header("Data Assets")]
        [SerializeField] private AgentStatData _statData;
        protected override AgentStatData StatData => _statData;

        private IMonsterTarget _monsterTarget;
        private IAgentMovementStop _movementStop;
        private Type _patrolWaitState;
        private Type _chaseState;
        private MonsterPlayerConnection _playerConnection;

        /// <summary>전용 Factory가 구성한 상태 목록에 전이를 연결하고 최초 순찰 대기를 시작한다.</summary>
        private protected void StartMonster(IMonsterTarget target, IAgentMovementStop movementStop,
            Type patrolWaitState, Type chaseState)
        {
            _monsterTarget = target;
            _movementStop = movementStop;
            _patrolWaitState = patrolWaitState;
            _chaseState = chaseState;

            base.Start();
            _playerConnection = new MonsterPlayerConnection(BindPlayer);
            _playerConnection.Connect();
            ChangeState(Health.IsDead.Value ? typeof(DeathState) : _patrolWaitState);
        }

        protected virtual void OnEnable()
        {
            // 최초 활성화는 StartMonster가 맡고, 이후에는 최신 Player를 기준으로 행동을 다시 고른다.
            if (_playerConnection == null)
                return;

            _playerConnection.Connect();
            Type aliveState = _monsterTarget.HasValidTarget ? _chaseState : _patrolWaitState;
            ChangeState(Health.IsDead.Value ? typeof(DeathState) : aliveState);
        }

        protected override void Update()
        {
            // State의 추적·상실 판단에 이번 프레임의 감지 결과를 사용한다.
            if (Health.IsDead.Value)
                _monsterTarget.Clear();
            else
                _monsterTarget.Refresh();

            base.Update();
        }

        protected virtual void OnDisable()
        {
            if (_playerConnection == null)
                return;

            _playerConnection.Disconnect();
            ExitCurrentState();
            _movementStop.Stop();
            _monsterTarget.Clear();
        }

        private void BindPlayer(PlayerController player)
        {
            if (player == null)
            {
                _monsterTarget.Clear();
                return;
            }

            _monsterTarget.BindPlayer(player.Health, player.GetComponent<Collider2D>());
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
