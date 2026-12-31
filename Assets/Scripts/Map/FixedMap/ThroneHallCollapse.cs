namespace ProjectRE
{
    using DG.Tweening;
    using UnityEngine;

    /// <summary>왕이 사라지는 순간 화면을 흰빛으로 덮고 홀과 배경음을 바꾼 뒤, 빛이 걷히면 거인을 켠다.</summary>
    public sealed class ThroneHallCollapse : MonoBehaviour
    {
        [SerializeField] private BossController _king;
        [SerializeField] private BossController _giant;
        [SerializeField] private GameObject _throneHall;
        [SerializeField] private GameObject _storm;

        [Header("연출")]
        [SerializeField, Tooltip("전투 화면 전체를 덮는 흰 그림입니다. Scene에서는 꺼 둡니다.")]
        private SpriteRenderer _flash;
        [SerializeField, Min(0f)] private float _flashHoldTime = 0.25f;
        [SerializeField, Min(0f)] private float _flashFadeTime = 0.8f;
        [SerializeField] private CameraShakeSettings _shake = new() { amplitude = 0.5f, duration = 0.8f };
        [SerializeField] private SoundCue _sound;
        [SerializeField, Tooltip("홀이 바뀌는 순간부터 재생하는 거인전 배경음입니다.")]
        private SoundCue _giantBgm;

        private void OnEnable() => _king.DeathFinished += Collapse;
        private void OnDisable() => _king.DeathFinished -= Collapse;

        private void Collapse()
        {
            _flash.enabled = true;
            _throneHall.SetActive(false);
            _storm.SetActive(true);
            Managers.Instance.Camera.Shake(_shake);
            Managers.Instance.Sound.Play(_sound);
            Managers.Instance.Sound.PlayBgm(_giantBgm);

            DOTween.Sequence().SetLink(gameObject)
                .AppendInterval(_flashHoldTime)
                .Append(_flash.DOFade(0f, _flashFadeTime))
                .OnComplete(RaiseGiant);
        }

        private void RaiseGiant()
        {
            _flash.enabled = false;
            _giant.gameObject.SetActive(true);
        }
    }
}
