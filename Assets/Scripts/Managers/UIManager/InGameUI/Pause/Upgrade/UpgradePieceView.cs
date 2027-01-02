namespace ProjectRE
{
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    /// <summary>강화 조각 한 종류를 얻은 수만큼 앞에서부터 켜고, 새로 늘어난 칸을 차례로 강조한다.</summary>
    public sealed class UpgradePieceView : MonoBehaviour
    {
        [SerializeField] private UpgradeDefinition _upgrade;
        [Tooltip("채워지는 순서대로 넣습니다.")]
        [SerializeField] private UpgradeReveal[] _pieces;
        [Tooltip("새 칸이 여러 개일 때 다음 칸이 나타나기까지의 간격(초)입니다.")]
        [SerializeField, Min(0f)] private float _revealInterval = 0.2f;

        public int Count { get; private set; }
        public int Capacity => _pieces.Length;

        public void Show(IEnumerable<string> upgradeIds, bool revealNew)
        {
            int shown = Count;
            Count = upgradeIds.Count(id => id == _upgrade.Id);

            for (int i = 0; i < _pieces.Length; i++)
            {
                if (i >= Count) _pieces[i].Hide();
                else if (revealNew && i >= shown) _pieces[i].Reveal((i - shown) * _revealInterval);
                else _pieces[i].Show();
            }
        }
    }
}
