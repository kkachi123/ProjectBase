namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    /// <summary>교전 상태와 등장, 이름 공개, 첫 행동 준비의 시점을 알린다.</summary>
    [RequireComponent(typeof(BossController))]
    public sealed class BossEngagement : MonoBehaviour
    {
        [SerializeField, Min(0f), Tooltip("전투 구역을 닫은 뒤 첫 행동까지 기다리는 시간(초)입니다.")]
        private float _preparationTime = 1f;
        [SerializeField, Tooltip("처음 만났을 때 카메라로 비추며 등장할 보스만 연결합니다. 비우면 교전과 함께 바로 등장합니다.")]
        private BossEntranceShot _entranceShot;

        private readonly BoolReactiveProperty _isEngaged = new();
        private readonly BoolReactiveProperty _isEntering = new();
        private float _readyAt;
        private bool _hasRevealed;

        public IReadOnlyReactiveProperty<bool> IsEngaged => _isEngaged;
        /// <summary>교전 중 등장 모션을 시작했는지 알린다. 카메라로 비추는 등장은 교전보다 늦게 시작한다.</summary>
        internal IReadOnlyReactiveProperty<bool> IsEntering => _isEntering;
        internal bool IsReady => _isEngaged.Value && Time.time >= _readyAt;

        /// <summary>보스가 처음 등장을 시작할 때 한 번 알린다.</summary>
        public event Action EntranceStarted;

        /// <summary>보스의 이름과 체력을 처음 보여 줄 때 한 번 알린다.</summary>
        public event Action Revealed;

        /// <summary>진입 시 교전을 시작하고 사망이나 대상 상실 시 해제한다.</summary>
        internal void UpdateEngagement(BossEncounter encounter, bool isDead)
        {
            if (isDead || !encounter.HasLivingPlayer)
            {
                EndEngagement();
                return;
            }

            if (_isEngaged.Value || !encounter.HasPlayerEnteredArena)
                return;

            _isEngaged.Value = true;
            if (_entranceShot != null && _entranceShot.IsFirstMeeting)
            {
                _readyAt = float.PositiveInfinity;
                _entranceShot.Play(StartEntrance, Reveal, () => _readyAt = Time.time);
                return;
            }

            _readyAt = Time.time + _preparationTime;
            StartEntrance();
            Reveal();
        }

        private void StartEntrance()
        {
            _isEntering.Value = true;
            if (!_hasRevealed)
                EntranceStarted?.Invoke();
        }

        private void Reveal()
        {
            if (_hasRevealed)
                return;

            _hasRevealed = true;
            Revealed?.Invoke();
        }

        /// <summary>최초 공개 이력은 유지하고 전투 구역을 해제한다.</summary>
        internal void EndEngagement()
        {
            _isEngaged.Value = false;
            _isEntering.Value = false;
        }
    }
}
