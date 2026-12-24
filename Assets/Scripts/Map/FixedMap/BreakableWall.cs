namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>
    /// Player 공격을 정해진 횟수만큼 받으면 부서졌다고 월드 상태에 기록하는 벽. 길을 여는 일은 `WallBrokenCondition`에 반응하는 컴포넌트가 맡는다.
    /// Player 공격이 찾는 Enemy 레이어의 Trigger Collider가 필요하다.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class BreakableWall : MonoBehaviour, IDamageable
    {
        [Tooltip("맵 Scene 안에서 고유한 Id입니다. 저장 파일의 기록 키가 되므로 배포 후 바꾸지 않습니다.")]
        [SerializeField] private string _id;
        [Tooltip("부서질 때까지 맞아야 하는 횟수입니다. 피해량과 관계없이 한 번으로 셉니다.")]
        [SerializeField, Min(1)] private int _hitsToBreak = 3;

        private int _hitCount;

        /// <summary>맞았지만 아직 부서지지 않았을 때 알린다.</summary>
        public event Action Cracked;
        /// <summary>마지막 공격을 받아 부서질 때 알린다.</summary>
        public event Action Broken;

        public bool IsBroken(WorldState world) => world.HasRecord(MapRecordKey.ForMapObject(this, _id));

        public bool TakeDamage(float damageAmount)
        {
            _hitCount++;
            if (_hitCount < _hitsToBreak)
            {
                Cracked?.Invoke();
                return true;
            }

            Broken?.Invoke();
            Managers.Instance.World.AddRecord(MapRecordKey.ForMapObject(this, _id));
            return true;
        }

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
            gameObject.layer = LayerMask.NameToLayer(LayerNames.Enemy);
        }
    }
}
