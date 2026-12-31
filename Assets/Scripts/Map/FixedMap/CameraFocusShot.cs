namespace ProjectRE
{
    using System;
    using System.Collections;
    using DG.Tweening;
    using UnityEngine;

    /// <summary>Player 조작을 멈추고 카메라로 지정한 곳을 비춘 뒤 Player에게 되돌린다.</summary>
    public sealed class CameraFocusShot : MonoBehaviour
    {
        [Tooltip("비출 위치입니다.")]
        [SerializeField] private Transform _focus;
        [Tooltip("카메라가 따라갈 이동 지점입니다. 재생할 때마다 카메라 위치에서 출발합니다.")]
        [SerializeField] private Transform _dolly;

        [Header("시간(초)")]
        [Tooltip("시작한 뒤 카메라가 움직이기까지 기다리는 시간입니다.")]
        [SerializeField, Min(0f)] private float _startDelay = 0.7f;
        [Tooltip("카메라가 비출 위치까지 가는 시간입니다.")]
        [SerializeField, Min(0f)] private float _moveTime = 0.75f;
        [Tooltip("도착한 뒤 비추는 시간입니다.")]
        [SerializeField, Min(0f)] private float _holdTime = 1.25f;
        [Tooltip("카메라가 Player에게 돌아오는 시간입니다. 끝나면 조작이 풀립니다.")]
        [SerializeField, Min(0f)] private float _returnTime = 1f;

        private PlayerInput _input;
        private Transform _player;
        private CameraFollow2D _follow;
        private bool _isPlaying;

        /// <summary>한 번 비추고 돌아온다. onArrived는 비출 위치에 도착했을 때, onFinished는 돌아와 조작이 풀렸을 때 불린다.</summary>
        public void Play(Action onArrived = null, Action onFinished = null) => StartCoroutine(Run(onArrived, onFinished));

        private IEnumerator Run(Action onArrived, Action onFinished)
        {
            Begin();
            yield return new WaitForSeconds(_startDelay);

            _dolly.position = (Vector2)_follow.transform.position;
            _follow.SetTarget(_dolly, snap: false);
            yield return MoveDolly(_focus.position, _moveTime);

            onArrived?.Invoke();
            yield return new WaitForSeconds(_holdTime);

            yield return MoveDolly(_player.position, _returnTime);
            End();
            onFinished?.Invoke();
        }

        private void Begin()
        {
            _input = Managers.Instance.Player.Input;
            _player = Managers.Instance.Player.CurrentPlayer.transform;
            _follow = Managers.Instance.Camera.CurrentFollow;
            _isPlaying = true;
            _input.SetInputBlocked(true);
        }

        private void End()
        {
            _isPlaying = false;
            _follow.SetTarget(_player, snap: false);
            _input.SetInputBlocked(false);
        }

        /// <summary>쓰러뜨리며 출구로 떨어지는 등 비추는 도중 맵이 내려가면 카메라와 조작을 되돌린다.</summary>
        private void OnDisable()
        {
            if (_isPlaying) End();
        }

        private YieldInstruction MoveDolly(Vector2 position, float duration) =>
            _dolly.DOMove(position, duration).SetEase(Ease.InOutSine).SetLink(_dolly.gameObject).WaitForCompletion();
    }
}
