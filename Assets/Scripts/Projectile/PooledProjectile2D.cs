namespace ProjectRE
{
    /// <summary>소멸 모션이 끝난 투사체를 대여한 풀로 돌려보낸다.</summary>
    public sealed class PooledProjectile2D : AgentProjectile2D
    {
        private SceneProjectilePool _pool;

        internal void SetPool(SceneProjectilePool pool) => _pool = pool;

        protected override void FinishProjectile() => _pool.Return(this);
    }
}
