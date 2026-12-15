namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    /// <summary>교전 상태와 첫 행동까지의 준비 시간을 관리한다.</summary>
    [RequireComponent(typeof(BossController))]
    public sealed class BossEngagement : MonoBehaviour
    {
        [SerializeField, Min(0f), Tooltip("전투 구역을 닫은 뒤 첫 행동까지 기다리는 시간(초)입니다.")]
        private float _preparationTime = 1f;

        private readonly BoolReactiveProperty _isEngaged = new();
        private float _readyAt;
        private bool _hasEngaged;

        public IReadOnlyReactiveProperty<bool> IsEngaged => _isEngaged;
        internal bool IsReady => _isEngaged.Value && Time.time >= _readyAt;

        /// <summary>보스가 처음 교전을 시작할 때 한 번 알린다.</summary>
        public event Action Engaged;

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

            _readyAt = Time.time + _preparationTime;
            _isEngaged.Value = true;
            if (_hasEngaged)
                return;

            _hasEngaged = true;
            Engaged?.Invoke();
        }

        /// <summary>최초 교전 이력은 유지하고 전투 구역을 해제한다.</summary>
        internal void EndEngagement() => _isEngaged.Value = false;
    }
}
