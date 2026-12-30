namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>바닥에서 불씨로 예고한 뒤 솟아 닿은 대상에게 피해를 주고 꺼지는 불기둥 하나.</summary>
    /// <remarks>솟고 꺼지는 시점은 Clip Event가 알린다.</remarks>
    [RequireComponent(typeof(Animator), typeof(Collider2D))]
    public sealed class FirePillar2D : MonoBehaviour
    {
        private static readonly int BurnState = Animator.StringToHash("Burn");
        private static readonly int OutState = Animator.StringToHash("Out");

        private Animator _animator;
        private Collider2D _hitbox;
        private Action<FirePillar2D> _onFinished;
        private float _damage;
        private LayerMask _targetMask;
        private bool _hasBurst;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _hitbox = GetComponent<Collider2D>();
        }

        /// <summary>정한 자리에서 불씨부터 시작한다. 다 꺼지면 onFinished로 알린다.</summary>
        internal void Ignite(Vector2 position, float damage, LayerMask targetMask, Action<FirePillar2D> onFinished)
        {
            transform.position = position;
            _damage = damage;
            _targetMask = targetMask;
            _onFinished = onFinished;
            _hasBurst = false;
            _hitbox.enabled = false;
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

            _hitbox.enabled = false;
            if (_animator.GetCurrentAnimatorStateInfo(0).shortNameHash != OutState)
                _animator.Play(OutState, 0, 0f);
        }

        // 기둥이 다 솟았다.
        public void OnPillarBurst()
        {
            _hasBurst = true;
            _hitbox.enabled = true;
        }

        // 밑동의 불이 사라졌다.
        public void OnPillarSettled() => _hitbox.enabled = false;

        public void OnPillarFinished()
        {
            gameObject.SetActive(false);
            _onFinished(this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if ((_targetMask.value & (1 << other.gameObject.layer)) != 0)
                AgentAttackHitUtility2D.Apply(other, _damage, transform.position);
        }
    }
}
