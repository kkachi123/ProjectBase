namespace ProjectRE
{
    using UnityEngine;

    // 같은 오브젝트의 체크포인트가 월드 상태의 현재 체크포인트인지를 표시 Animator의 IsCurrent 파라미터로 넘긴다.
    public class CheckpointAnimatorIndicator : MonoBehaviour
    {
        private static readonly int IsCurrentParam = Animator.StringToHash("IsCurrent");

        [SerializeField] private MapEntryPoint _entry;
        [SerializeField] private Animator _animator;

        private void OnEnable()
        {
            Managers.Instance.World.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            Managers.Instance.World.Changed -= Refresh;
        }

        private void Refresh()
        {
            WorldState world = Managers.Instance.World;
            bool isCurrent = world.CheckpointScene == gameObject.scene.name && world.CheckpointEntryId == _entry.Id;
            _animator.SetBool(IsCurrentParam, isCurrent);
        }

        private void Reset()
        {
            _entry = GetComponent<MapEntryPoint>();
            _animator = GetComponentInChildren<Animator>();
        }
    }
}
