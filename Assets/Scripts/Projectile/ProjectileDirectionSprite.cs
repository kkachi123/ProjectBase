namespace ProjectRE
{
    using UnityEngine;

    /// <summary>날아가는 방향에 맞는 그림을 골라 재생하고 그림이 기울지 않게 한다.</summary>
    /// <remarks>탄환은 발사 방향으로 돌린 뒤에 켠다. 켜질 때의 회전에서 방향을 읽는다.</remarks>
    public sealed class ProjectileDirectionSprite : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField, Tooltip("오른쪽부터 바로 아래까지 같은 각도로 나눈 방향 순서입니다. 방향마다 장 수가 같아야 합니다.")]
        private Sprite[] _sprites;
        [SerializeField, Min(2), Tooltip("오른쪽부터 바로 아래까지 나눈 방향의 수입니다. 나머지 방향은 그림을 뒤집어 씁니다.")]
        private int _directionCount = 2;
        [SerializeField, Min(0.01f), Tooltip("한 장을 보여 주는 시간(초)입니다.")]
        private float _frameDuration = 0.05f;

        private int _framesPerDirection;
        private int _firstFrame;
        private float _startedAt;

        private void Awake() => _framesPerDirection = _sprites.Length / _directionCount;

        private void OnEnable()
        {
            Vector2 direction = transform.right;
            float angle = Mathf.Atan2(Mathf.Abs(direction.y), Mathf.Abs(direction.x)) * Mathf.Rad2Deg;
            _firstFrame = Mathf.RoundToInt(angle / 90f * (_directionCount - 1)) * _framesPerDirection;
            _startedAt = Time.time;

            _renderer.transform.rotation = Quaternion.identity;
            _renderer.flipX = direction.x < 0f;
            _renderer.flipY = direction.y > 0f;
            ShowFrame();
        }

        private void Update() => ShowFrame();

        private void ShowFrame()
        {
            int frame = (int)((Time.time - _startedAt) / _frameDuration) % _framesPerDirection;
            _renderer.sprite = _sprites[_firstFrame + frame];
        }
    }
}
