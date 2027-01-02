namespace ProjectRE
{
    using UnityEngine;

    /// <summary>문이나 다리가 움직이기 시작할 때 소리를 한 번 재생한다.</summary>
    public sealed class ProgressMoverSoundEmitter : MonoBehaviour
    {
        [SerializeField] private ProgressMover _mover;
        [SerializeField] private SoundCue _move;

        private void OnEnable() => _mover.MoveStarted += Play;
        private void OnDisable() => _mover.MoveStarted -= Play;

        private void Play() => Managers.Instance.Sound.Play(_move);
    }
}
