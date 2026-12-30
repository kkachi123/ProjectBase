namespace ProjectRE
{
    using DG.Tweening;
    using UnityEngine;

    /// <summary>진행 조건을 만족하기 전에는 빛을 잃은 모습만 보여 주고, 만족하면 카메라로 비추며 획득물로 바꾼다. 맵에 들어올 때는 연출 없이 맞춘다.</summary>
    public sealed class PickupSealReveal : ProgressReaction
    {
        [Tooltip("조건을 만족한 뒤에만 켜 둘 획득물입니다. Prefab에서는 꺼 둡니다.")]
        [SerializeField] private OneTimePickup _pickup;
        [Tooltip("조건을 만족하기 전에 보여 줄 빛을 잃은 모습입니다.")]
        [SerializeField] private GameObject _sealed;
        [SerializeField] private CameraFocusShot _shot;

        [Header("빛 연출")]
        [Tooltip("퍼지는 빛 그림입니다. Prefab에서는 꺼 둡니다.")]
        [SerializeField] private SpriteRenderer _burst;
        [Tooltip("빛이 커지는 시간(초)입니다. 다 커지면 획득물로 바뀝니다.")]
        [SerializeField, Min(0f)] private float _growTime = 0.25f;
        [SerializeField, Min(0f)] private float _growScale = 1.35f;
        [Tooltip("빛이 퍼지며 사라지는 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _fadeTime = 0.55f;
        [SerializeField, Min(0f)] private float _fadeScale = 2.6f;
        [SerializeField] private SoundCue _revealSound;

        private bool _isPlaced;
        private bool _isRevealed;

        protected override void Apply(bool isMet)
        {
            // 지키는 적을 두기 전에 얻은 세이브에서는 빛을 잃은 모습도 남기지 않는다.
            if (_pickup.IsTaken)
            {
                _sealed.SetActive(false);
                return;
            }

            bool isEntering = !_isPlaced;
            _isPlaced = true;
            if (!isMet || _isRevealed) return;

            _isRevealed = true;
            if (isEntering) ShowPickup();
            else _shot.Play(PlayBurst);
        }

        private void PlayBurst()
        {
            Managers.Instance.Sound.Play(_revealSound);

            Transform burst = _burst.transform;
            burst.localScale = Vector3.zero;
            _burst.gameObject.SetActive(true);
            DOTween.Sequence().SetLink(gameObject)
                .Append(burst.DOScale(_growScale, _growTime).SetEase(Ease.OutQuad))
                .AppendCallback(ShowPickup)
                .Append(burst.DOScale(_fadeScale, _fadeTime).SetEase(Ease.OutQuad))
                .Join(_burst.DOFade(0f, _fadeTime))
                .OnComplete(() => _burst.gameObject.SetActive(false));
        }

        private void ShowPickup()
        {
            _sealed.SetActive(false);
            _pickup.gameObject.SetActive(true);
        }
    }
}
