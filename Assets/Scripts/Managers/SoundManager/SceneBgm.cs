namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Scene이 시작되면 지정한 배경음을 재생한다.</summary>
    public class SceneBgm : MonoBehaviour
    {
        [SerializeField] private SoundCue _bgm;

        private void Start()
        {
            // 맵 Scene을 Run 없이 그대로 Play하면 Managers가 없다.
            if (Managers.Instance == null) return;

            Managers.Instance.Sound.PlayBgm(_bgm);
        }
    }
}
