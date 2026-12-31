namespace ProjectRE
{
    using UnityEngine;

    /// <summary>함정에 접촉한 대상에게 진입할 때 한 번 피해를 준다.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class TrapContactDamage : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _damage = 1f;
        [SerializeField] private LayerMask _targetLayers;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if ((_targetLayers.value & (1 << other.gameObject.layer)) == 0) return;
            other.GetComponentInParent<IDamageable>().TakeDamage(_damage);
        }
    }
}
