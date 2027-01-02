namespace ProjectRE
{
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>두 맵 칸을 잇는 길. 양쪽을 다 가 봤으면 밝게, 한쪽만 가 봤으면 어둡게 그리고 반대쪽 칸의 윤곽을 보여 준다.</summary>
    public sealed class MapPathView : MonoBehaviour
    {
        [SerializeField] private MapNodeView _from;
        [SerializeField] private MapNodeView _to;
        [SerializeField] private Image[] _lines;
        [Tooltip("선 뒤에 까는 어두운 가장자리입니다. 다른 길의 선을 가리지 않도록 모든 선보다 뒤에 둡니다.")]
        [SerializeField] private GameObject _edge;
        [SerializeField] private Color _visitedColor;
        [SerializeField] private Color _unvisitedColor;

        /// <summary>양쪽 칸의 방문 여부가 정해진 뒤에 부른다.</summary>
        public void Show()
        {
            bool isKnown = _from.IsVisited || _to.IsVisited;
            bool isVisited = _from.IsVisited && _to.IsVisited;
            gameObject.SetActive(isKnown);
            _edge.SetActive(isKnown);

            foreach (Image line in _lines)
                line.color = isVisited ? _visitedColor : _unvisitedColor;

            // 여러 길이 겹치는 구간은 가 본 길의 밝은 선이 위에 보이게 한다.
            if (isVisited) transform.SetAsLastSibling();
            else if (isKnown) (_from.IsVisited ? _to : _from).ShowOutline();
        }
    }
}
