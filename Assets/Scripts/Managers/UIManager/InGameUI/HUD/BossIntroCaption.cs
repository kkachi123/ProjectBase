namespace ProjectRE
{
    using TMPro;
    using UniRx;
    using UnityEngine;

    /// <summary>첫 공격 전에 하단의 보스 이름을 서서히 지운다.</summary>
    public sealed class BossIntroCaption : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _text;

        /// <summary>준비 시간 동안 이름을 보여 주고 교전이 중단되면 즉시 숨긴다.</summary>
        public void Show(string displayName, BossEngagement engagement)
        {
            _text.text = displayName;
            _text.alpha = 1f;
            gameObject.SetActive(true);
            float start = Time.time;
            Observable.EveryUpdate().TakeUntilDisable(this).Subscribe(_ =>
            {
                _text.alpha = 1f - Mathf.InverseLerp(0.6f, 1f, Time.time - start);
                if (!engagement.IsEngaged.Value || _text.alpha <= 0f)
                    gameObject.SetActive(false);
            });
        }
    }
}
