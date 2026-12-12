namespace ProjectRE
{
    using UnityEngine;

    /// <summary>보스 한 종의 표시 정보(이름 등).</summary>
    [CreateAssetMenu(fileName = "BossProfile", menuName = "Agent/Boss Profile")]
    public sealed class BossProfile : ScriptableObject
    {
        [Tooltip("보스 체력 바 등 화면에 표시하는 이름입니다.")]
        [SerializeField] private string _displayName;

        public string DisplayName => _displayName;
    }
}
