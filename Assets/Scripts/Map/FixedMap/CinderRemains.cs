namespace ProjectRE
{
    using UniRx;
    using UnityEngine;

    /// <summary>보스가 사라진 뒤 마지막 돌무더기 그림을 잠시 보여 준다.</summary>
    public sealed class CinderRemains : MonoBehaviour
    {
        [SerializeField] private BossController _boss;
        [SerializeField] private SpriteRenderer _visual;
        [SerializeField] private SpriteRenderer _remains;
        [SerializeField, Min(0f)] private float _holdDuration = 2f;
        [SerializeField, Min(0.01f)] private float _fadeDuration = 0.5f;

        /// <summary>사망 모션이 끝나는 순간의 그림을 받는다.</summary>
        private void OnEnable()
        {
            if (_boss != null) _boss.DeathFinished += Show;
        }

        /// <summary>맵을 벗어나면 남은 그림과 구독을 정리한다.</summary>
        private void OnDisable()
        {
            if (_boss != null) _boss.DeathFinished -= Show;
            _remains.enabled = false;
        }

        /// <summary>마지막 그림의 위치와 방향을 복사하고 게임 시간에 맞춰 지운다.</summary>
        private void Show()
        {
            _remains.sprite = _visual.sprite;
            _remains.transform.SetPositionAndRotation(_visual.transform.position, _visual.transform.rotation);
            _remains.transform.localScale = _visual.transform.lossyScale;
            _remains.flipX = _visual.flipX;
            _remains.color = _visual.color;
            _remains.enabled = true;
            float fadeAt = Time.time + _holdDuration;
            Color color = _remains.color;
            Observable.EveryUpdate().TakeUntilDisable(this).Subscribe(_ =>
            {
                color.a = 1f - Mathf.Clamp01((Time.time - fadeAt) / _fadeDuration);
                _remains.color = color;
                if (color.a <= 0f) _remains.gameObject.SetActive(false);
            });
        }
    }
}
