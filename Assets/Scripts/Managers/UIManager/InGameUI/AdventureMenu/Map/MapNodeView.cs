namespace ProjectRE
{
    using TMPro;
    using UnityEngine;

    /// <summary>지도의 맵 한 칸. 가 봤으면 그림과 이름을, 이어진 길만 알면 윤곽을 보여 준다.</summary>
    public sealed class MapNodeView : MonoBehaviour
    {
        [Tooltip("이 칸이 나타내는 맵 Scene 이름입니다.")]
        [SerializeField] private string _sceneName;
        [SerializeField] private GameObject _visited;
        [SerializeField] private GameObject _outline;
        [SerializeField] private TextMeshProUGUI _name;
        [SerializeField] private Color _nameColor;
        [Tooltip("지금 있는 맵의 이름 색입니다.")]
        [SerializeField] private Color _currentNameColor;
        [Tooltip("지금 있는 맵의 이름판입니다.")]
        [SerializeField] private GameObject _currentPlate;

        public string SceneName => _sceneName;
        public bool IsVisited { get; private set; }

        public void Show(bool isVisited, bool isCurrent)
        {
            IsVisited = isVisited;
            _visited.SetActive(isVisited);
            _outline.SetActive(false);
            _currentPlate.SetActive(isCurrent);
            _name.color = isCurrent ? _currentNameColor : _nameColor;
        }

        public void ShowOutline() => _outline.SetActive(true);
    }
}
