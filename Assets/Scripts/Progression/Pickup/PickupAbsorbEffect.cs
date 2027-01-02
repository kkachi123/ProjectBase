namespace ProjectRE
{
    using System;
    using System.Collections;
    using UnityEngine;

    /// <summary>
    /// 깨진 획득물의 조각을 흩뿌렸다가 하나씩 Player의 몸으로 모은다. 닿을 때마다 빛나고 마지막에 크게 퍼진다.
    /// 여는 애니메이션의 깨지는 프레임 Event가 시작하므로 Animator와 같은 오브젝트에 둔다.
    /// </summary>
    public sealed class PickupAbsorbEffect : MonoBehaviour
    {
        [Serializable]
        private struct Shard
        {
            public SpriteRenderer piece;
            [Tooltip("날아가는 동안 남는 꼬리입니다.")]
            public ParticleSystem trail;
            [Tooltip("깨진 자리에서 흩어지는 거리입니다.")]
            public Vector2 spread;
        }

        [Tooltip("목록의 순서대로 하나씩 날아갑니다. Prefab에서는 꺼 둡니다.")]
        [SerializeField] private Shard[] _shards;

        [Header("시간(초)")]
        [SerializeField, Min(0.01f)] private float _spreadTime = 0.14f;
        [Tooltip("깨진 뒤 첫 조각이 날아가기까지의 시간입니다.")]
        [SerializeField, Min(0f)] private float _firstDeparture = 0.13f;
        [SerializeField, Min(0f)] private float _departureInterval = 0.028f;
        [SerializeField, Min(0.01f)] private float _flyTime = 0.21f;

        [Header("움직임")]
        [Tooltip("날아가기 전에 한 번 부풀어 오르는 높이입니다.")]
        [SerializeField] private float _arcHeight = 0.38f;
        [Tooltip("1초에 도는 각도입니다. 픽셀이 기울지 않도록 90도씩 돌립니다.")]
        [SerializeField] private float _spinSpeed = 570f;

        [Header("Player에게 닿을 때")]
        [Tooltip("Player의 몸 가운데를 따라다니는 빛의 부모입니다.")]
        [SerializeField] private Transform _glow;
        [SerializeField] private ParticleSystem _arrivalFlash;
        [SerializeField] private ParticleSystem _finalBurst;

        private Collider2D _target;
        private int _remaining;

        private Vector2 TargetPosition => _target.bounds.center;

        /// <summary>여는 애니메이션의 깨지는 프레임 Event에서 호출한다.</summary>
        public void Absorb()
        {
            _target = Managers.Instance.Player.CurrentPlayer.GetComponent<Collider2D>();
            _remaining = _shards.Length;
            StartCoroutine(FollowTarget());
            for (int i = 0; i < _shards.Length; i++)
                StartCoroutine(Fly(_shards[i], _firstDeparture + i * _departureInterval, i % 2 == 0 ? 1f : -1f));
        }

        private IEnumerator FollowTarget()
        {
            while (true)
            {
                _glow.position = TargetPosition;
                yield return null;
            }
        }

        private IEnumerator Fly(Shard shard, float departure, float spinDirection)
        {
            Transform piece = shard.piece.transform;
            Vector2 origin = piece.position;
            shard.piece.gameObject.SetActive(true);

            float elapsed = 0f;
            for (; elapsed < departure; elapsed += Time.deltaTime)
            {
                float rest = 1f - Mathf.Clamp01(elapsed / _spreadTime);
                piece.SetPositionAndRotation(origin + shard.spread * (1f - rest * rest * rest), Spin(elapsed, spinDirection));
                yield return null;
            }

            shard.trail.Play();
            Vector2 start = piece.position;
            Vector2 control = start + shard.spread * 0.35f + Vector2.up * _arcHeight;
            for (; elapsed < departure + _flyTime; elapsed += Time.deltaTime)
            {
                float progress = (elapsed - departure) / _flyTime;
                progress *= progress;
                Vector2 position = Vector2.Lerp(Vector2.Lerp(start, control, progress), Vector2.Lerp(control, TargetPosition, progress), progress);
                piece.SetPositionAndRotation(position, Spin(elapsed, spinDirection));
                yield return null;
            }

            shard.piece.enabled = false;
            shard.trail.Stop();
            _arrivalFlash.Emit(1);
            _remaining--;
            if (_remaining == 0) _finalBurst.Play();
        }

        private Quaternion Spin(float elapsed, float direction) =>
            Quaternion.Euler(0f, 0f, Mathf.Round(elapsed * _spinSpeed / 90f) * 90f * direction);
    }
}
