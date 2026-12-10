namespace ProjectRE
{
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private Camera _cameraPrefab;

    public Camera CurrentCamera { get; private set; }
    public CameraFollow2D CurrentFollow { get; private set; }
    public CameraShake CurrentShake { get; private set; }

    public void BindTarget(Transform target)
    {
        if (target == null)
        {
            Debug.LogWarning("[CameraManager] Target is missing.");
            return;
        }

        Camera camera = GetOrCreateCamera();
        if (camera == null)
        {
            Debug.LogError("[CameraManager] Camera is missing.");
            return;
        }

        CameraFollow2D follow = GetOrCreateFollow(camera);
        follow.SetTarget(target);
    }

    // 대상 위치를 경계 안에서 즉시 비춘다.
    public void ResetCameraPosition(Vector3 position)
    {
        Camera camera = GetOrCreateCamera();
        if (camera == null) return;

        GetOrCreateFollow(camera).SnapTo(position);
    }

    // 현재 맵의 카메라 이동 영역을 지정한다.
    public void SetBounds(Rect bounds)
    {
        Camera camera = GetOrCreateCamera();
        if (camera == null) return;

        GetOrCreateFollow(camera).SetBounds(bounds);
    }

    private Camera GetOrCreateCamera()
    {
        if (CurrentCamera != null)
            return CurrentCamera;

        if (Camera.main != null)
        {
            CurrentCamera = Camera.main;
            return CurrentCamera;
        }

        if (_cameraPrefab != null)
        {
            CurrentCamera = Instantiate(_cameraPrefab);
            CurrentCamera.gameObject.name = _cameraPrefab.gameObject.name;
            if (!CurrentCamera.CompareTag("MainCamera"))
                CurrentCamera.tag = "MainCamera";

            return CurrentCamera;
        }

        CurrentCamera = FindFirstObjectByType<Camera>();
        return CurrentCamera;
    }

    // 현재 카메라를 흔든다.
    public void Shake(CameraShakeSettings settings)
    {
        Camera camera = GetOrCreateCamera();
        if (camera == null) return;

        GetOrCreateShake(camera).Shake(settings);
    }

    private CameraShake GetOrCreateShake(Camera camera)
    {
        if (CurrentShake != null)
            return CurrentShake;

        CurrentShake = camera.GetComponent<CameraShake>();
        if (CurrentShake == null)
            CurrentShake = camera.gameObject.AddComponent<CameraShake>();

        return CurrentShake;
    }

    private CameraFollow2D GetOrCreateFollow(Camera camera)
    {
        if (CurrentFollow != null)
            return CurrentFollow;

        CurrentFollow = camera.GetComponent<CameraFollow2D>();
        if (CurrentFollow == null)
            CurrentFollow = camera.gameObject.AddComponent<CameraFollow2D>();

        return CurrentFollow;
    }
}
}
