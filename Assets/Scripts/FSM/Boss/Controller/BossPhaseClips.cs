namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>페이즈가 바뀌면 2페이즈 애니메이션 묶음으로 바꾼다. 이 컴포넌트가 붙은 보스만 그로기 뒤에 페이즈가 바뀐다.</summary>
    [RequireComponent(typeof(BossController))]
    public sealed class BossPhaseClips : MonoBehaviour
    {
        [SerializeField] private Animator _animator;
        [SerializeField, Tooltip("같은 Animator에서 클립만 바꾼 2페이즈 묶음입니다.")]
        private AnimatorOverrideController _secondPhase;

        private BossController _controller;

        private void Awake() => _controller = GetComponent<BossController>();
        private void OnEnable() => _controller.StateChanged += OnStateChanged;
        private void OnDisable() => _controller.StateChanged -= OnStateChanged;

        // 재생 중인 모션의 위치는 그대로 이어진다.
        private void OnStateChanged(Type state)
        {
            if (state == typeof(BossPhaseChangeState))
                _animator.runtimeAnimatorController = _secondPhase;
        }
    }
}
