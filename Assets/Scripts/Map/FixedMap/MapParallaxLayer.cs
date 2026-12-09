namespace ProjectRE
{
using UnityEngine;

// 맵 배경 레이어를 카메라 위치에 비례해 옮긴다. 카메라가 순간 이동해도 같은 위치를 계산하도록 누적하지 않는다.
// 카메라 추적(LateUpdate) 이후에 실행되도록 순서를 늦춘다.
[DefaultExecutionOrder(100)]
public class MapParallaxLayer : MonoBehaviour
{
    [Tooltip("0 = 지형과 같이 움직임, 1 = 카메라에 고정. 원경일수록 크게 둔다.")]
    [SerializeField] private Vector2 _factor = new Vector2(0.5f, 0f);

    private Vector3 _origin;

    private void Awake()
    {
        _origin = transform.position;
    }

    private void LateUpdate()
    {
        CameraManager cameraManager = Managers.Instance != null ? Managers.Instance.Camera : null;
        Camera camera = cameraManager != null ? cameraManager.CurrentCamera : null;
        if (camera == null) return;

        // 카메라가 배치 위치를 비출 때 배치한 그대로 보이고, 멀어질수록 factor만큼 따라간다.
        Vector3 cameraPosition = camera.transform.position;
        transform.position = new Vector3(
            _origin.x + (cameraPosition.x - _origin.x) * _factor.x,
            _origin.y + (cameraPosition.y - _origin.y) * _factor.y,
            _origin.z);
    }
}
}
