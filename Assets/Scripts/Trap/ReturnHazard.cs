namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Player가 닿으면 피해를 주고 마지막 복귀 지점으로 돌려보내는 가시.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class ReturnHazard : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _damage = 1f;

        private void OnTriggerEnter2D(Collider2D other)
        {
            TestPlayerManager player = Managers.Instance.Player;
            if (!player.IsCurrentPlayer(other)) return;

            // 무적 중이면 피해 없이 복귀만 한다. 쓰러졌으면 복귀하지 않고 리스폰을 기다린다.
            Health health = player.CurrentPlayer.Health;
            health.TakeDamage(_damage);
            if (health.IsDead.Value) return;

            Managers.Instance.AdventureRun.ReturnFromHazard();
        }

        private void Reset() => GetComponent<Collider2D>().isTrigger = true;
    }
}
