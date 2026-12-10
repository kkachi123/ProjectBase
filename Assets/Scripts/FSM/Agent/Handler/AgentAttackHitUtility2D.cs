namespace ProjectRE
{
    using UnityEngine;

    /// <summary>대상 하나에 피해와 넉백 전달.</summary>
    public static class AgentAttackHitUtility2D
    {
        /// <summary>피해가 들어갔으면 true.</summary>
        public static bool Apply(Collider2D target, float damage, Vector3 origin, float knockbackMultiplier = 1f)
        {
            return ApplyWithKnockback(target, damage, (target.transform.position - origin).normalized, knockbackMultiplier);
        }

        /// <summary>피해가 들어갔으면 true.</summary>
        public static bool ApplyWithKnockback(Collider2D target, float damage, Vector2 direction, float multiplier)
        {
            if (!target.TryGetComponent(out IDamageable damageable) || !damageable.TakeDamage(damage))
                return false;

            if (target.TryGetComponent(out IKnockbackListener knockbackListener))
                knockbackListener.HandleKnockback(direction, multiplier);
            return true;
        }
    }
}
