namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Play Scene이 등록한 카메라에 추적 대상·경계·흔들림 요청을 전달한다.</summary>
    public class CameraManager : MonoBehaviour
    {
        private CameraShake _shake;

        public Camera CurrentCamera { get; private set; }
        public CameraFollow2D CurrentFollow { get; private set; }

        // Play Scene의 PlayCamera가 Awake에서 호출한다.
        public void Register(Camera camera, CameraFollow2D follow, CameraShake shake)
        {
            CurrentCamera = camera;
            CurrentFollow = follow;
            _shake = shake;
        }

        public void BindTarget(Transform target) => CurrentFollow.SetTarget(target);

        // 대상 위치를 경계 안에서 즉시 비춘다.
        public void ResetCameraPosition(Vector3 position) => CurrentFollow.SnapTo(position);

        // 현재 맵의 카메라 이동 영역을 지정한다.
        public void SetBounds(Rect bounds) => CurrentFollow.SetBounds(bounds);

        // 현재 카메라를 흔든다.
        public void Shake(CameraShakeSettings settings) => _shake.Shake(settings);
    }
}
