namespace ProjectRE
{
    using UnityEngine;

    // Player가 닿으면 체력을 회복하고 월드 상태의 체크포인트로 등록한다. 같은 오브젝트의 MapEntryPoint를 리스폰 입장 위치로 쓴다.
    // MapEntryPoint는 MapRoot._entryPoints에도 할당해야 리스폰 시 찾을 수 있다. 표시는 CheckpointIndicator가 맡는다.
    [RequireComponent(typeof(Collider2D))]
    public class MapCheckpoint : MonoBehaviour
    {
        [SerializeField] private MapEntryPoint _entry;
        [Tooltip("새 체크포인트로 등록될 때 재생합니다.")]
        [SerializeField] private SoundCue _registerSound;

        private void OnTriggerEnter2D(Collider2D other)
        {
            // 맵 Scene을 Run 없이 그대로 Play하면 Managers가 없다.
            if (Managers.Instance == null || !Managers.Instance.Player.IsCurrentPlayer(other)) return;

            Managers.Instance.Player.CurrentPlayer.Health.RestoreFull();
            WorldState world = Managers.Instance.World;
            bool isNewCheckpoint = world.CheckpointScene != gameObject.scene.name || world.CheckpointEntryId != _entry.Id;
            world.SetCheckpoint(gameObject.scene.name, _entry.Id);
            if (isNewCheckpoint)
                Managers.Instance.Sound.Play(_registerSound);
        }

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
            _entry = GetComponent<MapEntryPoint>();
        }
    }
}
