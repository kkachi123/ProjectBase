namespace ProjectRE
{
    using UnityEngine;

    /// <summary>직선 투사체 이동·충돌·소멸.</summary>
    [RequireComponent(typeof(Animator), typeof(Rigidbody2D))]
    public class AgentProjectile2D : MonoBehaviour
    {
        private static readonly int DissolvingParameter = Animator.StringToHash("IsDissolving");
        private static readonly int FlightState = Animator.StringToHash("Flight");

        private ProjectileDataSO _data;
        private Vector2 _direction;
        private Vector2 _origin;
        private LayerMask _targetMask;
        private float _damage;
        private float _remaining;
        private bool _active;
        private Animator _animator;
        private Rigidbody2D _body;
        private bool _dissolving;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
        }

        // 독립 수명을 초기화하고 동시 발사 시 첫 투사체만 발사음을 재생할 수 있게 한다.
        public virtual void Initialize(ProjectileDataSO data, Vector2 direction, float damage, LayerMask targetMask,
            Vector2 origin, bool playLaunchSound = true)
        {
            _data = data;
            _direction = direction;
            _damage = damage;
            _targetMask = targetMask;
            _origin = origin;
            _remaining = data.Lifetime;
            _body.simulated = true;
            _active = true;
            // 공격 준비음이 발사까지 이어지는 투사체는 발사음을 비워 둔다.
            if (playLaunchSound && data.LaunchSound != null)
                PlaySound(data.LaunchSound);
        }

        private void FixedUpdate()
        {
            if (_active) Advance(Time.fixedDeltaTime);
        }

        /// <summary>비행 중 물리 갱신마다 정해진 방향으로 직진하고 수명이 끝나면 소멸을 시작한다.</summary>
        protected virtual void Advance(float deltaTime)
        {
            if (_remaining <= 0f)
            {
                BeginDeath();
                return;
            }

            float step = Mathf.Min(deltaTime, _remaining);
            _body.MovePosition(_body.position + _direction * (_data.Speed * step));
            _remaining -= step;
        }

        // 첫 유효 접촉에서 피해 또는 장애물 충돌을 처리한다.
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!_active) return;

            int layer = 1 << other.gameObject.layer;
            if ((_data.ObstacleMask.value & layer) != 0)
            {
                if (_data.PassesOneWayPlatforms && other.usedByEffector)
                    return;

                PlaySound(_data.HitSound);
                BeginDeath();
                return;
            }

            if ((_targetMask.value & layer) == 0 || !other.TryGetComponent<IDamageable>(out _))
                return;

            AgentAttackHitUtility2D.Apply(other, _damage, _origin);
            PlaySound(_data.HitSound);
            BeginDeath();
        }

        private static void PlaySound(SoundCue cue)
        {
            Managers.Instance.Sound.Play(cue);
        }

        /// <summary>비행과 판정을 멈추고 소멸 모션을 시작한다.</summary>
        public void BeginDeath()
        {
            _active = false;
            _dissolving = true;
            _body.simulated = false;
            if (_data.KeepsImpactUpright)
                transform.rotation = Quaternion.identity;
            _animator.SetBool(DissolvingParameter, true);
        }

        // 소멸 Clip 종료 Event.
        public void OnProjectileDeathFinished()
        {
            if (!_dissolving)
                return;

            _dissolving = false;
            FinishProjectile();
        }

        protected virtual void FinishProjectile() => Destroy(gameObject);

        // 재사용 투사체의 소멸 상태를 해제하고 비행 모션을 처음부터 재생한다.
        protected void RestartFlight()
        {
            _animator.SetBool(DissolvingParameter, false);
            _animator.Play(FlightState, 0, 0f);
            _animator.Update(0f);
        }
    }
}
