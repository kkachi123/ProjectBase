namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Play Scene의 카메라를 CameraManager에 등록한다.</summary>
    [RequireComponent(typeof(Camera), typeof(CameraFollow2D), typeof(CameraShake))]
    public sealed class PlayCamera : MonoBehaviour
    {
        private void Awake() =>
            Managers.Instance.Camera.Register(GetComponent<Camera>(), GetComponent<CameraFollow2D>(), GetComponent<CameraShake>());
    }
}
