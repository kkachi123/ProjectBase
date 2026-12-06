namespace ProjectRE
{
    using UnityEngine;

    /// <summary>대상 하나에 피해와 넉백 전달.</summary>
    public static class AgentAttackHitUtility2D
    {
        public static void Apply(Collider2D target, float damage, Vector3 origin)
        {
            if (!target.TryGetComponent(out IDamageable damageable) || !damageable.TakeDamage(damage))
                return;

            if (target.TryGetComponent(out IKnockbackListener knockbackListener))
                knockbackListener.HandleKnockback((target.transform.position - origin).normalized);
        }
    }
}
