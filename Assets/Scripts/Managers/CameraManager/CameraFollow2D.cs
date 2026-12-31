namespace ProjectRE
{
    using UnityEngine;

    [RequireComponent(typeof(Camera))]
    public class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Vector3 _offset = new Vector3(0f, 0f, -10f);
        [SerializeField] private float _followSpeed = 8f;

        [SerializeField] private Transform _target;

        private Camera _camera;
        private Rect _bounds;
        private bool _hasBounds;
        // 흔들림 등 추적 뒤에 더해진 오프셋과 섞이지 않도록 추적 위치를 따로 보관한다.
        private Vector3 _followPosition;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _followPosition = transform.position;
        }

        private void LateUpdate()
        {
            if (_target != null)
            {
                Vector3 desiredPosition = ClampToBounds(_target.position + _offset);
                float t = 1f - Mathf.Exp(-_followSpeed * Time.deltaTime);
                _followPosition = Vector3.Lerp(_followPosition, desiredPosition, t);
            }

            transform.position = _followPosition;
        }

        public void SetTarget(Transform target, bool snap = true)
        {
            _target = target;
            if (snap && _target != null)
                SnapTo(_target.position);
        }

        // 대상 위치를 경계 안에서 바로 비춘다.
        public void SnapTo(Vector3 targetPosition)
        {
            _followPosition = ClampToBounds(targetPosition + _offset);
            transform.position = _followPosition;
        }

        // 카메라 화면이 월드 영역 밖을 비추지 않게 제한한다.
        public void SetBounds(Rect bounds)
        {
            _bounds = bounds;
            _hasBounds = true;
        }

        // 화면보다 좁은 축은 경계 중앙에 고정한다.
        private Vector3 ClampToBounds(Vector3 position)
        {
            if (!_hasBounds) return position;

            float halfHeight = _camera.orthographicSize;
            float halfWidth = halfHeight * _camera.aspect;
            position.x = ClampAxis(position.x, _bounds.xMin, _bounds.xMax, halfWidth);
            position.y = ClampAxis(position.y, _bounds.yMin, _bounds.yMax, halfHeight);
            return position;
        }

        private static float ClampAxis(float value, float min, float max, float halfSize)
        {
            if (max - min <= halfSize * 2f) return (min + max) * 0.5f;
            return Mathf.Clamp(value, min + halfSize, max - halfSize);
        }
    }
}
