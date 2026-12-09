namespace ProjectRE
{
    /// <summary>소멸 모션이 끝난 투사체를 대여한 풀로 돌려보낸다.</summary>
    public sealed class PooledProjectile2D : AgentProjectile2D
    {
        private SceneProjectilePool _pool;

        internal void SetPool(SceneProjectilePool pool) => _pool = pool;

        /// <summary>대여한 탄환을 활성화하고 발사 전 준비탄으로 비행 모션부터 보이게 한다.</summary>
        internal void PrepareHeld()
        {
            gameObject.SetActive(true);
            RestartFlight();
        }

        protected override void FinishProjectile() => _pool.Return(this);
    }
}
