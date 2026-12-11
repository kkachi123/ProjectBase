namespace ProjectRE
{
    using UnityEngine;

    // 같은 오브젝트의 체크포인트가 월드 상태의 현재 체크포인트인지를 표시 Animator의 IsCurrent 파라미터로 넘긴다.
    public class CheckpointAnimatorIndicator : MonoBehaviour
    {
        private static readonly int IsCurrentParam = Animator.StringToHash("IsCurrent");

        [SerializeField] private MapEntryPoint _entry;
        [SerializeField] private Animator _animator;

        private WorldState _world;

        private void OnEnable()
        {
            // 맵 Scene을 Run 없이 그대로 Play하면 Managers가 없다.
            if (Managers.Instance == null) return;

            _world = Managers.Instance.World;
            _world.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (_world == null) return;

            _world.Changed -= Refresh;
            _world = null;
        }

        private void Refresh()
        {
            bool isCurrent = _world.CheckpointScene == gameObject.scene.name && _world.CheckpointEntryId == _entry.Id;
            _animator.SetBool(IsCurrentParam, isCurrent);
        }

        private void Reset()
        {
            _entry = GetComponent<MapEntryPoint>();
            _animator = GetComponentInChildren<Animator>();
        }
    }
}
