namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    /// <summary>
    /// 보스 처치를 월드 상태에 기록하고 지정한 입장 위치를 체크포인트로 등록한다.
    /// 이미 처치했으면 보스의 Start 전에 보스를 끈다.
    /// </summary>
    public class BossDefeatRecord : MonoBehaviour
    {
        [Tooltip("맵 Scene 안에서 고유한 Id입니다. 저장 파일의 기록 키가 되므로 배포 후 바꾸지 않습니다.")]
        [SerializeField] private string _id;
        [SerializeField] private Health _bossHealth;
        [Tooltip("처치 후 이어하기·리스폰 위치로 등록할 입장 위치입니다.")]
        [SerializeField] private MapEntryPoint _checkpointEntry;

        private IDisposable _deathSubscription;

        private string RecordKey => MapRecordKey.ForMapObject(this, _id);

        private void Awake()
        {
            // 맵 Scene을 Run 없이 그대로 Play하면 Managers가 없다.
            if (Managers.Instance == null) return;

            if (Managers.Instance.World.HasRecord(RecordKey))
                _bossHealth.gameObject.SetActive(false);
        }

        private void Start()
        {
            if (Managers.Instance == null) return;

            _deathSubscription = _bossHealth.IsDead.Where(isDead => isDead).First().Subscribe(_ => Record());
        }

        private void Record()
        {
            WorldState world = Managers.Instance.World;
            world.AddRecord(RecordKey);
            world.SetCheckpoint(gameObject.scene.name, _checkpointEntry.Id);
        }

        private void OnDestroy() => _deathSubscription?.Dispose();
    }
}
