namespace ProjectRE
{
    using UnityEngine;

    // 지름길 문의 개방 여부에 따라 표시 색을 바꾼다. 열린 색은 표시 오브젝트의 원래 색이다.
    public class ShortcutDoorIndicator : MonoBehaviour
    {
        [SerializeField] private ShortcutDoorLock _lock;
        [SerializeField] private SpriteRenderer _visual;
        [SerializeField] private Color _closedColor = new Color(0.35f, 0.38f, 0.45f);

        private Color _openColor;
        private WorldState _world;

        private void Awake() => _openColor = _visual.color;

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

        private void Refresh() => _visual.color = _lock.IsOpen(_world) ? _openColor : _closedColor;

        private void Reset()
        {
            _lock = GetComponent<ShortcutDoorLock>();
            _visual = GetComponentInChildren<SpriteRenderer>();
        }
    }
}
