namespace ProjectRE
{
    using UnityEngine;

    /// <summary>
    /// Player가 걸어서 지나가는 맵 가장자리. 카메라 경계 바깥에 두어 화면을 벗어난 뒤 이동하게 한다.
    /// 대상 입장 위치는 돌아오는 가장자리에 닿지 않는 땅 위에 둔다.
    /// </summary>
    public class MapEdgeExit : MapExit
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            TestPlayerManager player = Managers.Instance.Player;
            if (!player.IsCurrentPlayer(other)) return;

            // 쓰러진 Player가 아래쪽 가장자리로 떨어지면 맵을 옮기지 않고 리스폰을 기다린다.
            if (player.CurrentPlayer.Health.IsDead.Value) return;

            TryTravel();
        }

        private void Reset() => GetComponent<Collider2D>().isTrigger = true;
    }
}
