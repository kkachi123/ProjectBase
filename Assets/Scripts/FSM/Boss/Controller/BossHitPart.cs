namespace ProjectRE
{
    using UnityEngine;

    /// <summary>몸의 한 부위가 받은 피해를 보스 본체의 체력에 넘긴다. 맞을 수 있는 때는 클립이 Collider로 정한다.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class BossHitPart : MonoBehaviour, IDamageable
    {
        [SerializeField] private Health _body;

        public bool TakeDamage(float damageAmount) => _body.TakeDamage(damageAmount);
    }
}
