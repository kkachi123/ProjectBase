namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Pool;
    using UnityEngine.SceneManagement;

    /// <summary>씬과 투사체 Prefab별로 준비탄과 발사된 탄환의 재사용을 관리한다.</summary>
    internal sealed class SceneProjectilePool : MonoBehaviour
    {
        private static readonly Dictionary<(Scene, PooledProjectile2D), SceneProjectilePool> Pools = new();
        private (Scene, PooledProjectile2D) _key;
        private ObjectPool<PooledProjectile2D> _pool;

        internal static SceneProjectilePool GetOrCreate(Scene scene, PooledProjectile2D prefab)
        {
            var key = (scene, prefab);
            if (Pools.TryGetValue(key, out var existing))
                return existing;

            var root = new GameObject(prefab.name + " Pool");
            SceneManager.MoveGameObjectToScene(root, scene);
            var pool = root.AddComponent<SceneProjectilePool>();
            pool._key = key;
            pool._pool = new ObjectPool<PooledProjectile2D>(
                () => pool.Create(prefab), null, pool.Store, DestroyProjectile);
            Pools.Add(key, pool);
            return pool;
        }

        internal PooledProjectile2D Rent()
        {
            var projectile = _pool.Get();
            var body = projectile.GetComponent<Rigidbody2D>();
            body.simulated = false;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            return projectile;
        }

        internal void Return(PooledProjectile2D projectile) => _pool?.Release(projectile);

        private PooledProjectile2D Create(PooledProjectile2D prefab)
        {
            var projectile = Instantiate(prefab, transform);
            projectile.gameObject.SetActive(false);
            projectile.SetPool(this);
            return projectile;
        }

        private void Store(PooledProjectile2D projectile)
        {
            projectile.gameObject.SetActive(false);
            projectile.transform.SetParent(transform, false);
        }

        private static void DestroyProjectile(PooledProjectile2D projectile)
        {
            if (projectile != null)
                Destroy(projectile.gameObject);
        }

        private void OnDestroy()
        {
            Pools.Remove(_key);
            var pool = _pool;
            _pool = null;
            pool?.Dispose();
        }
    }
}
