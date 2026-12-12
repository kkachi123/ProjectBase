namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>보스의 교전 시작을 한 번 판정해 알린다.</summary>
    [RequireComponent(typeof(BossController))]
    public sealed class BossEngagement : MonoBehaviour
    {
        private BossController _controller;
        private bool _enteredInitialState;

        /// <summary>보스가 처음 교전을 시작할 때 한 번 알린다.</summary>
        public event Action Engaged;

        // 첫 State 진입(BossController.Start)도 받도록 Awake에서 구독한다.
        private void Awake()
        {
            _controller = GetComponent<BossController>();
            _controller.StateChanged += OnStateChanged;
        }

        private void OnDestroy()
        {
            if (_controller == null) return;

            _controller.StateChanged -= OnStateChanged;
        }

        // 보스는 Player가 전투 구역에 들어와야 첫 State(대기)를 벗어나므로, 그 전환을 교전 시작으로 본다.
        private void OnStateChanged(Type stateType)
        {
            if (!_enteredInitialState)
            {
                _enteredInitialState = true;
                return;
            }

            _controller.StateChanged -= OnStateChanged;
            _controller = null;
            Engaged?.Invoke();
        }
    }
}
