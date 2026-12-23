namespace ProjectRE
{
    using UnityEngine;

    /// <summary>보스 한 종의 고유 Id와 표시 정보(이름 등).</summary>
    [CreateAssetMenu(fileName = "BossProfile", menuName = "Agent/Boss Profile")]
    public sealed class BossProfile : ScriptableObject
    {
        [Tooltip("처치 기록 키로 쓰는 고유 Id입니다. 배포 후 바꾸지 않습니다.")]
        [SerializeField] private string _id;
        [Tooltip("보스 체력 바 등 화면에 표시하는 이름입니다.")]
        [SerializeField] private string _displayName;

        public string Id => _id;
        public string DisplayName => _displayName;
    }
}
