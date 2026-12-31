namespace ProjectRE
{
    using TMPro;
    using UniRx;
    using UnityEngine;

    /// <summary>첫 공격 전에 하단의 보스 이름을 서서히 지운다.</summary>
    public sealed class BossIntroCaption : MonoBehaviour
    {
        private const float FadeTime = 0.4f;

        [SerializeField] private TextMeshProUGUI _text;

        /// <summary>정한 시간(초) 동안 이름을 보여 주고 교전이 중단되면 즉시 숨긴다.</summary>
        public void Show(string displayName, BossEngagement engagement, float duration)
        {
            _text.text = displayName;
            _text.alpha = 1f;
            gameObject.SetActive(true);
            float start = Time.time;
            Observable.EveryUpdate().TakeUntilDisable(this).Subscribe(_ =>
            {
                _text.alpha = 1f - Mathf.InverseLerp(duration - FadeTime, duration, Time.time - start);
                if (!engagement.IsEngaged.Value || _text.alpha <= 0f)
                    gameObject.SetActive(false);
            });
        }
    }
}
