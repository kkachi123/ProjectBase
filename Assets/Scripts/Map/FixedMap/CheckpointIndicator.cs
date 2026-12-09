namespace ProjectRE
{
    using UnityEngine;

    // 같은 오브젝트의 체크포인트가 월드 상태의 현재 체크포인트인지에 따라 표시 색을 바꾼다.
    public class CheckpointIndicator : MonoBehaviour
    {
        [SerializeField] private MapEntryPoint _entry;
        [SerializeField] private SpriteRenderer _visual;
        [SerializeField] private Color _activeColor = new Color(0.3f, 0.9f, 1f);

        private Color _inactiveColor;
        private WorldState _world;

        private void Awake() => _inactiveColor = _visual.color;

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
            _visual.color = isCurrent ? _activeColor : _inactiveColor;
        }

        private void Reset()
        {
            _entry = GetComponent<MapEntryPoint>();
            _visual = GetComponentInChildren<SpriteRenderer>();
        }
    }
}
