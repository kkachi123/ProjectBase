namespace ProjectRE
{
    using UnityEngine;

    /// <summary>클립 Animation Event가 고른 화면 흔들림을 그 프레임에 재생한다. Animator가 있는 오브젝트에 붙인다.</summary>
    public sealed class AnimationShakeRelay : MonoBehaviour
    {
        [SerializeField, Tooltip("클립 Event의 정수 인자가 이 목록의 번호입니다.")]
        private CameraShakeSettings[] _shakes;

        /// <summary>클립 Animation Event가 호출한다.</summary>
        public void Shake(int index) => Managers.Instance.Camera.Shake(_shakes[index]);
    }
}
