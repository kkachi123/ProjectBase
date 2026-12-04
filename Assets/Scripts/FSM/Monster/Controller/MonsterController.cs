namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>일반 몬스터의 Player 연결과 FSM 실행 수명.</summary>
    public abstract class MonsterController : AgentController
    {
        private IMonsterTarget _monsterTarget;
        private IAgentMovementStop _movementStop;
        private Type _patrolWaitState;
        private Type _chaseState;
        private MonsterPlayerConnection _playerConnection;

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
            if (_playerConnection == null)
                return;

            _playerConnection.Connect();
            Type aliveState = _monsterTarget.HasValidTarget ? _chaseState : _patrolWaitState;
            ChangeState(Health.IsDead.Value ? typeof(DeathState) : aliveState);
        }

        protected override void Update()
        {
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
