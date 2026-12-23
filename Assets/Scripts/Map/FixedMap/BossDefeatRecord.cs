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
        [Tooltip("처치를 기록할 보스입니다. 프로필의 Id가 저장 파일의 기록 키가 됩니다.")]
        [SerializeField] private BossProfile _boss;
        [SerializeField] private Health _bossHealth;
        [Tooltip("처치 후 이어하기·리스폰 위치로 등록할 입장 위치입니다.")]
        [SerializeField] private MapEntryPoint _checkpointEntry;

        private IDisposable _deathSubscription;

        private string RecordKey => MapRecordKey.ForBoss(_boss);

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
