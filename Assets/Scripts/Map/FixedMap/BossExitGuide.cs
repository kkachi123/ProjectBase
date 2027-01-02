namespace ProjectRE
{
    using System.Collections;
    using UnityEngine;

    /// <summary>보스가 무너지면 카메라로 나가는 길을 비추며 등불을 차례로 켠다. 처치한 뒤 다시 들어오면 연출 없이 켜 둔다.</summary>
    [RequireComponent(typeof(CameraFocusShot))]
    public sealed class BossExitGuide : MonoBehaviour
    {
        [SerializeField, Tooltip("이미 처치한 맵에서 등불을 켜 둘 조건입니다.")]
        private ProgressCondition _defeated;
        [SerializeField] private BossController _boss;
        [SerializeField, Tooltip("켜는 순서대로 넣은 불빛입니다. 맵에서는 꺼 둡니다.")]
        private GameObject[] _lights;
        [SerializeField, Min(0f), Tooltip("등불을 하나 켠 뒤 다음 등불을 켤 때까지의 시간(초)입니다.")]
        private float _interval = 0.3f;
        [SerializeField, Tooltip("등불이 켜질 때마다 재생합니다.")]
        private SoundCue _lightSound;

        private void Start()
        {
            if (_defeated.IsMet(Managers.Instance.World))
            {
                foreach (GameObject light in _lights) light.SetActive(true);
                return;
            }

            // 보스와 같은 맵에서 함께 사라지므로 구독을 해제하지 않는다.
            _boss.DeathFinished += Guide;
        }

        private void Guide() =>
            GetComponent<CameraFocusShot>().Play(onArrived: () => StartCoroutine(LightUp()));

        private IEnumerator LightUp()
        {
            foreach (GameObject light in _lights)
            {
                light.SetActive(true);
                Managers.Instance.Sound.Play(_lightSound);
                yield return new WaitForSeconds(_interval);
            }
        }
    }
}
