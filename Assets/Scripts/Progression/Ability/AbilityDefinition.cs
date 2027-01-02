namespace ProjectRE
{
    using UnityEngine;

    /// <summary>해금 능력 하나의 Id와 표시 이름, 조작 안내. Id는 월드 상태와 저장 파일의 키로 쓴다.</summary>
    [CreateAssetMenu(fileName = "Ability", menuName = "ProjectRE/Progression/Ability")]
    public class AbilityDefinition : ScriptableObject
    {
        [Tooltip("월드 상태·저장 파일에 기록되는 고유 Id입니다. 저장 호환을 위해 배포 후 바꾸지 않습니다.")]
        [SerializeField] private string _id;
        [Tooltip("획득 안내 등에 표시할 이름입니다.")]
        [SerializeField] private string _displayName;
        [Tooltip("얻었을 때와 조작표에 보여 줄 조작입니다.")]
        [SerializeField] private ControlHint _controlHint;

        public string Id => _id;
        public string DisplayName => _displayName;
        public ControlHint ControlHint => _controlHint;
    }
}
