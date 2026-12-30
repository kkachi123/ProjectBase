namespace ProjectRE
{
    using UnityEngine;

    /// <summary>바닥을 타고 한쪽으로 솟아 나가며 앞부분에 닿은 대상에게 피해를 주고 사라지는 충격파 하나.</summary>
    /// <remarks>앞부분 판정의 자리와 솟고 사라지는 시점은 Clip이 정한다.</remarks>
    [RequireComponent(typeof(Collider2D))]
    public sealed class GroundShockwave2D : MonoBehaviour
    {
        private Collider2D _hitbox;
        private float _damage;
        private LayerMask _targetMask;

        private void Awake() => _hitbox = GetComponent<Collider2D>();

        /// <summary>놓인 자리에서 direction 쪽으로 번진다.</summary>
        internal void Launch(float direction, float damage, LayerMask targetMask)
        {
            transform.localScale = new Vector3(direction, 1f, 1f);
            _damage = damage;
            _targetMask = targetMask;
        }

        // 끝까지 솟았다. 남은 그림에는 피해가 없다.
        public void OnWaveSettled() => _hitbox.enabled = false;

        public void OnWaveFinished() => Destroy(gameObject);

        private void OnTriggerEnter2D(Collider2D other)
        {
            if ((_targetMask.value & (1 << other.gameObject.layer)) != 0)
                AgentAttackHitUtility2D.Apply(other, _damage, transform.position);
        }
    }
}
