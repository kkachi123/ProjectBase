namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>보스가 처음 전투를 시작할 때 등장 효과음을 한 번 재생한다.</summary>
    [RequireComponent(typeof(BossController))]
    public sealed class BossEngageSoundEmitter : MonoBehaviour
    {
        [SerializeField] private SoundCue _engage;

        private BossController _controller;
        private bool _enteredInitialState;

        // 첫 State 진입(BossController.Start)도 받도록 Awake에서 구독한다.
        private void Awake()
        {
            // Managers 없이 실행한 Scene(InGame 등)에는 SoundManager가 없다.
            if (Managers.Instance == null) return;

            _controller = GetComponent<BossController>();
            _controller.StateChanged += OnStateChanged;
        }

        private void OnDestroy()
        {
            if (_controller == null) return;

            _controller.StateChanged -= OnStateChanged;
        }

        // 보스는 Player가 전투 구역에 들어와야 첫 State(대기)를 벗어나므로, 그 전환을 등장으로 본다.
        private void OnStateChanged(Type stateType)
        {
            if (!_enteredInitialState)
            {
                _enteredInitialState = true;
                return;
            }

            Managers.Instance.Sound.Play(_engage);
            _controller.StateChanged -= OnStateChanged;
            _controller = null;
        }
    }
}
