namespace ProjectRE
{
    using UnityEngine;
    /// <summary>Setup이 조립한 Player FSM을 실행하고 스폰 준비와 Run 실패를 알린다.</summary>
    [RequireComponent(typeof(PlayerSetup))]
    public class PlayerController : AgentController
    {

        [Header("Data Assets")]
        [SerializeField] private PlayerStatData _statData;
        [SerializeField] private PlayerSetup _setup;
        protected override AgentStatData StatData => _statData;

        public Stamina Stamina => _runtime?.Stamina;

        private PlayerRuntime _runtime;

        protected override void Awake()
        {
            base.Awake();
            _runtime = _setup.Build(_statData, Health, this);
            _states = _runtime.States;
        }

        protected override void Start()
        {
            // 전환 콜백을 연결하고 첫 지상 상태에 진입한다.
            base.Start();
            ChangeState(_runtime.InitialState);
        }

        protected override void FixedUpdate() => _runtime.Ground.UpdateGroundedStatus();

        /// <summary>현재 State 종료 후 개체별 공격 SO 복제본 제거.</summary>
        protected override void OnDestroy()
        {
            base.OnDestroy();
            _runtime?.Attack.Dispose();
        }

        /// <summary>진행 중인 동작을 끝내고 시작 상태로 되돌린다.</summary>
        public void ReturnToInitialState() => ChangeState(_runtime.InitialState);

        #region State Animation Event
        public override void OnDeathFinished()
        {
            Managers.Instance.AdventureRun.FailRun();
        }
        #endregion

    }
}
