namespace ProjectRE
{
    using DG.Tweening;
    using UnityEngine;

    /// <summary>톱니를 초기 위치와 지정된 거리 사이에서 왕복시킨다.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class SawPatrol : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _travelDistance = 3f;
        [SerializeField, Min(0.01f)] private float _speed = 2f;

        private void Start() =>
            GetComponent<Rigidbody2D>().DOMoveX(transform.position.x + _travelDistance, _speed).SetSpeedBased()
                .SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(UpdateType.Fixed).SetLink(gameObject);
    }
}
