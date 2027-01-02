namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>열려 있는 동안 닿은 대상에게 피해와 넉백을 주는 판정 영역.</summary>
    /// <remarks>범위는 Collider가, 언제 열고 닫을지는 이 영역을 쓰는 쪽이 정한다.</remarks>
    [RequireComponent(typeof(Collider2D))]
    public sealed class DamageZone2D : MonoBehaviour
    {
        [SerializeField, Tooltip("켜면 안에 있는 동안 계속 맞힙니다. 맞는 간격은 피격 대상의 무적 시간이 정합니다.")]
        private bool _hitsRepeatedly;
        [SerializeField, Min(0f), Tooltip("적중했을 때 피격 대상의 기본 넉백에 곱하는 값입니다. 0이면 그 자리에 묶습니다.")]
        private float _knockbackMultiplier = 1f;

        /// <summary>피해를 준 대상마다 알린다.</summary>
        public event Action<Transform> TargetHit;

        private readonly List<Collider2D> _touching = new();
        private Collider2D _area;
        private float _damage;
        private LayerMask _targetMask;

        private void Awake() => _area = GetComponent<Collider2D>();

        internal void Open(float damage, LayerMask targetMask)
        {
            _damage = damage;
            _targetMask = targetMask;
            _area.enabled = true;
        }

        internal void Close() => _area.enabled = false;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!_hitsRepeatedly)
                TryHit(other);
        }

        // 가만히 서 있는 대상은 물리가 쉬어 OnTriggerStay2D가 오지 않으므로 직접 찾는다.
        private void FixedUpdate()
        {
            if (!_hitsRepeatedly || !_area.enabled)
                return;

            _area.Overlap(_touching);
            foreach (Collider2D target in _touching)
                TryHit(target);
        }

        private void TryHit(Collider2D other)
        {
            if ((_targetMask.value & (1 << other.gameObject.layer)) != 0
                && AgentAttackHitUtility2D.Apply(other, _damage, transform.position, _knockbackMultiplier))
                TargetHit?.Invoke(other.transform);
        }
    }
}
