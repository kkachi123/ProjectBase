namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>바닥에서 솟아 타다가 꺼지는 불기둥 하나.</summary>
    /// <remarks>불씨 예고의 길이와 솟고 꺼지는 시점은 Clip이 정하고, 솟아 있는 동안 판정 영역을 연다.</remarks>
    [RequireComponent(typeof(Animator), typeof(DamageZone2D))]
    public sealed class FirePillar2D : MonoBehaviour
    {
        private static readonly int BurnState = Animator.StringToHash("Burn");
        private static readonly int OutState = Animator.StringToHash("Out");

        [SerializeField, Tooltip("기둥이 솟는 순간 재생합니다.")]
        private SoundCue _burstSound;

        private Animator _animator;
        private DamageZone2D _damageZone;
        private Action<FirePillar2D> _onFinished;
        private float _damage;
        private LayerMask _targetMask;
        private bool _hasBurst;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _damageZone = GetComponent<DamageZone2D>();
        }

        /// <summary>정한 자리에서 처음부터 시작한다. 다 꺼지면 onFinished로 알린다.</summary>
        internal void Ignite(Vector2 position, float damage, LayerMask targetMask, Action<FirePillar2D> onFinished)
        {
            transform.position = position;
            _damage = damage;
            _targetMask = targetMask;
            _onFinished = onFinished;
            _hasBurst = false;
            _damageZone.Close();
            gameObject.SetActive(true);
            _animator.Play(BurnState, 0, 0f);
        }

        /// <summary>불씨는 바로 지우고, 솟은 기둥은 꺼지는 모션으로 넘긴다.</summary>
        internal void Extinguish()
        {
            if (!_hasBurst)
            {
                OnPillarFinished();
                return;
            }

            _damageZone.Close();
            if (_animator.GetCurrentAnimatorStateInfo(0).shortNameHash != OutState)
                _animator.Play(OutState, 0, 0f);
        }

        // 기둥이 다 솟았다.
        public void OnPillarBurst()
        {
            _hasBurst = true;
            _damageZone.Open(_damage, _targetMask);
            Managers.Instance.Sound.Play(_burstSound);
        }

        // 밑동의 불이 사라졌다.
        public void OnPillarSettled() => _damageZone.Close();

        public void OnPillarFinished()
        {
            gameObject.SetActive(false);
            _onFinished(this);
        }
    }
}
