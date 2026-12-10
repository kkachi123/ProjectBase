namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>
    /// Agent 공통 초기화, 현재 State 실행·전환·종료, Animation Event 전달을 담당한다.
    /// </summary>
    /// <remarks>하위 Controller가 Factory의 상태 목록을 등록하고 시작 상태를 선택한다.</remarks>
    [RequireComponent(typeof(Health))]
    public abstract class AgentController : MonoBehaviour, IAgentAnimationListener , IAnimationEventSource
    {
        [Header("Core Components")]
        [SerializeField] protected AgentAnimationEventProxy _animationEventProxy;
        protected abstract AgentStatData StatData { get; }
        public Health Health { get; private set; }
        public event Action OnAnimationEnded;
        /// <summary>새 State에 진입한 뒤 그 State 타입을 알린다.</summary>
        public event Action<Type> StateChanged;

        [Header("State Machine")]
        protected Dictionary<Type, AgentStateBase> _states = new();
        protected AgentStateBase _currentState;

        protected virtual void Awake()
        {
            Health = GetComponent<Health>();
            Health.Initialize(StatData.maxHealth);

            _animationEventProxy.Initialize(this);
        }

        /// <summary>상태 목록을 채운 뒤 첫 State에 진입하기 전에 전환 콜백을 연결한다.</summary>
        protected virtual void Start()
        {
            foreach (AgentStateBase state in _states.Values)
            {
                state.OnTransition += ChangeState;
            }
        }
        protected virtual void Update()
        {
            _currentState?.Execute(Time.deltaTime);
        }
        protected abstract void FixedUpdate();

        /// <summary>오브젝트 파괴 시 현재 State 구독과 상태 전환 연결 해제.</summary>
        protected virtual void OnDestroy()
        {
            ExitCurrentState();
            foreach (AgentStateBase state in _states.Values)
                state.OnTransition -= ChangeState;
        }

        /// <summary>현재 State를 비운 뒤 종료해 비활성화 후 파괴될 때 Exit가 중복되지 않게 한다.</summary>
        protected void ExitCurrentState()
        {
            AgentStateBase exitingState = _currentState;
            _currentState = null;
            exitingState?.Exit();
        }

        /// <summary>등록된 상태 타입으로 전환. 이전 State 종료 후 새 State 진입.</summary>
        public virtual void ChangeState(Type stateType)
        {
            if (_states.TryGetValue(stateType, out AgentStateBase newState))
            {
                _currentState?.Exit();
                _currentState = newState;
                _currentState.Enter();
                StateChanged?.Invoke(stateType);
            }
        }
    
        /// <summary>Animation Event를 현재 State 동작 또는 공용 종료 이벤트로 전달.</summary>
        public virtual void OnAnimationEvent(AnimEventType type, int intParameter = 0)
        {
            if (type == AnimEventType.OnFrame)
            {
                if (_currentState is AttackState attackState)
                    attackState.OnAttackFrame(intParameter);
                return;
            }

            if (type != AnimEventType.End)
                return;

            if (_currentState is DeathState)
            {
                OnDeathFinished();
                return;
            }

            if (_currentState is AttackState endingAttack)
                endingAttack.OnAttackAnimationEnd();

            // 일반 모션의 종료 신호는 현재 State에 등록된 전이 규칙에서 소비한다.
            OnAnimationEnded?.Invoke();
        }
        public virtual void OnDeathFinished() => Destroy(gameObject);
    }
}
