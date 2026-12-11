namespace ProjectRE
{
    using UnityEngine;

    // 지름길 문의 개방 여부에 따라 표시 Sprite를 바꾼다. 열린 Sprite는 표시 오브젝트의 원래 Sprite다.
    public class ShortcutDoorSpriteIndicator : MonoBehaviour
    {
        [SerializeField] private ShortcutDoorLock _lock;
        [SerializeField] private SpriteRenderer _visual;
        [SerializeField] private Sprite _closedSprite;

        private Sprite _openSprite;
        private WorldState _world;

        private void Awake() => _openSprite = _visual.sprite;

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

        private void Refresh() => _visual.sprite = _lock.IsOpen(_world) ? _openSprite : _closedSprite;

        private void Reset()
        {
            _lock = GetComponent<ShortcutDoorLock>();
            _visual = GetComponentInChildren<SpriteRenderer>();
        }
    }
}
