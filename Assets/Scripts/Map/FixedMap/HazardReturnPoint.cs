namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Player가 지나가면 자기 위치를 가시에 닿았을 때 돌아올 복귀 지점으로 알린다. 가시 구간 앞뒤의 안전한 땅에 둔다.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class HazardReturnPoint : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!Managers.Instance.Player.IsCurrentPlayer(other)) return;

            Managers.Instance.AdventureRun.SetHazardReturn(transform.position);
        }

        private void Reset() => GetComponent<Collider2D>().isTrigger = true;
    }
}
