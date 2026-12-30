namespace ProjectRE
{
    using UnityEngine;

    /// <summary>보스가 사라지면 쓰러진 자리에 유품을 남기고, 처치한 뒤 다시 들어오면 맵에 놓아 둔 자리에 보여 준다.</summary>
    public sealed class BossRemains : MonoBehaviour
    {
        [SerializeField, Tooltip("다시 들어왔을 때 유품을 보여 줄 조건입니다. 처치를 기록하지 않는 보스는 비워 둡니다.")]
        private ProgressCondition _defeated;
        [SerializeField] private BossController _boss;
        [SerializeField] private SpriteRenderer _visual;
        [SerializeField] private SpriteRenderer _remains;

        private void Start()
        {
            _remains.enabled = _defeated != null && _defeated.IsMet(Managers.Instance.World);
            _boss.DeathFinished += LeaveAtBoss;
        }

        // 유품은 사망 모션의 마지막 그림이라 보스의 위치와 방향만 맞추면 이어진다.
        private void LeaveAtBoss()
        {
            _remains.transform.position = _visual.transform.position;
            _remains.transform.localScale = _visual.transform.lossyScale;
            _remains.flipX = _visual.flipX;
            _remains.enabled = true;
        }
    }
}
