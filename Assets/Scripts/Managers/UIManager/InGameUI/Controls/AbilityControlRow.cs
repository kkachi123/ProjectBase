namespace ProjectRE
{
    using UnityEngine;

    /// <summary>능력을 얻은 뒤에만 그 조작을 조작표에 보여준다.</summary>
    public sealed class AbilityControlRow : MonoBehaviour
    {
        [SerializeField] private AbilityDefinition _ability;
        [Tooltip("이 오브젝트의 자식이어야 합니다. 얻기 전에는 꺼 둡니다.")]
        [SerializeField] private ControlHintRow _row;

        private void OnEnable()
        {
            _row.Show(_ability.ControlHint);
            _row.gameObject.SetActive(Managers.Instance.World.IsUnlocked(_ability));
        }
    }
}
