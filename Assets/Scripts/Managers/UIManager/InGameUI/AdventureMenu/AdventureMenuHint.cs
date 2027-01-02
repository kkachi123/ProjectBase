namespace ProjectRE
{
    using UnityEngine;

    /// <summary>첫 강화 조각을 얻으면 모험 화면을 여는 조작을 한 번 알려준다.</summary>
    public sealed class AdventureMenuHint : MonoBehaviour
    {
        [SerializeField] private ControlHint _hint;

        private bool _hasPiece;

        private void Awake()
        {
            _hasPiece = HasPiece();
            Managers.Instance.World.Changed += OnWorldChanged;
        }

        private void OnDestroy() => Managers.Instance.World.Changed -= OnWorldChanged;

        private void OnWorldChanged()
        {
            if (_hasPiece || !HasPiece()) return;

            _hasPiece = true;
            Managers.Instance.UI.InGameUI.ControlHints.Show(_hint);
        }

        private static bool HasPiece() => Managers.Instance.World.Upgrades.Count > 0;
    }
}
