namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Pool;
    using UnityEngine.SceneManagement;

    /// <summary>불기둥을 재사용하며 요청한 자리에 놓고, 타고 있는 기둥을 한꺼번에 끈다.</summary>
    internal sealed class FirePillarPool
    {
        private readonly ObjectPool<FirePillar2D> _pool;
        private readonly List<FirePillar2D> _burning = new();
        private readonly float _damage;
        private readonly LayerMask _targetMask;

        public bool HasBurning => _burning.Count > 0;

        public FirePillarPool(Scene scene, FirePillar2D prefab, float damage, LayerMask targetMask)
        {
            _damage = damage;
            _targetMask = targetMask;
            var root = new GameObject(prefab.name + " Pool");
            SceneManager.MoveGameObjectToScene(root, scene);
            _pool = new ObjectPool<FirePillar2D>(() => Object.Instantiate(prefab, root.transform));
        }

        public void Ignite(Vector2 position)
        {
            FirePillar2D pillar = _pool.Get();
            _burning.Add(pillar);
            pillar.Ignite(position, _damage, _targetMask, Return);
        }

        public void ExtinguishAll()
        {
            // 불씨는 끄는 즉시 목록에서 빠지므로 뒤에서부터 센다.
            for (int i = _burning.Count - 1; i >= 0; i--)
            {
                // 맵이 내려갈 때는 기둥이 보스보다 먼저 제거될 수 있다.
                if (_burning[i] != null)
                    _burning[i].Extinguish();
            }
        }

        private void Return(FirePillar2D pillar)
        {
            _burning.Remove(pillar);
            _pool.Release(pillar);
        }
    }
}
