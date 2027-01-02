namespace ProjectRE
{
    using System;
    using DG.Tweening;
    using UnityEngine;

    /// <summary>진행 조건이 바뀌면 대상을 닫힌 자세와 열린 자세 사이에서 움직인다. 맵에 들어올 때는 움직임 없이 맞춘다. 자세는 부모 기준 값이다.</summary>
    public sealed class ProgressMover : ProgressReaction
    {
        [SerializeField] private Transform _target;
        [Tooltip("조건을 만족하기 전 대상의 위치와 회전입니다. 부모 기준 값을 씁니다.")]
        [SerializeField] private Transform _closedPoint;
        [Tooltip("조건을 만족한 뒤 대상의 위치와 회전입니다. 부모 기준 값을 씁니다.")]
        [SerializeField] private Transform _openPoint;
        [Tooltip("움직이는 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _duration = 0.6f;
        [SerializeField] private Ease _ease = Ease.OutQuad;

        /// <summary>맵에 있는 동안 움직이기 시작할 때마다 알린다. 맵에 들어와 자리를 맞출 때는 알리지 않는다.</summary>
        public event Action MoveStarted;

        private bool _isPlaced;
        private bool _isOpen;

        protected override void Apply(bool isMet)
        {
            if (_isPlaced && _isOpen == isMet) return;

            Transform point = isMet ? _openPoint : _closedPoint;
            if (_isPlaced)
                MoveTo(point);
            else
                _target.SetLocalPositionAndRotation(point.localPosition, point.localRotation);

            _isPlaced = true;
            _isOpen = isMet;
        }

        private void MoveTo(Transform point)
        {
            _target.DOLocalMove(point.localPosition, _duration).SetEase(_ease).SetLink(_target.gameObject);
            _target.DOLocalRotateQuaternion(point.localRotation, _duration).SetEase(_ease).SetLink(_target.gameObject);
            MoveStarted?.Invoke();
        }
    }
}
