namespace ProjectRE
{
    using System;
    using UnityEngine;
    using UniRx;

    public interface IDamageable
    {
        /// <summary>피해로 체력이 줄었으면 true를 반환합니다.</summary>
        bool TakeDamage(float damageAmount);
    }

    public class Health : MonoBehaviour, IDamageable
    {
        [SerializeField]
        private FloatReactiveProperty _currentHealth = new FloatReactiveProperty();
        public IReadOnlyReactiveProperty<float> CurrentHealth => _currentHealth;
        public float MaxHealth { get; private set; }

        private BoolReactiveProperty _isDead = new BoolReactiveProperty();
        public IReadOnlyReactiveProperty<bool> IsDead => _isDead;

        /// <summary>피해로 체력이 줄어든 직후 알립니다. 쓰러지는 피해에서도 `Died`보다 먼저 알립니다.</summary>
        public event Action Damaged;
        /// <summary>체력이 0이 되어 쓰러진 순간 알립니다.</summary>
        public event Action Died;

        /// <summary>등장처럼 피해를 받지 않아야 하는 동안 켭니다. 켜져 있으면 모든 피해를 무시합니다.</summary>
        public bool IsInvulnerable { get; set; }

        /// <summary>피해를 받은 뒤의 무적이 이어지고 있는지 알립니다. 쓰러지면 꺼집니다.</summary>
        public bool IsHitInvulnerable => !_isDead.Value && Time.time < _invulnerableUntil;

        private float _hitInvulnerabilityDuration;
        private float _invulnerableUntil;

        public void Initialize(float maxHealth)
        {
            _invulnerableUntil = 0f;
            _currentHealth.Value = maxHealth;
            MaxHealth = maxHealth;
            _isDead.Value = false;
        }

        /// <summary>피해를 받은 뒤 무적이 지속될 게임 시간(초)을 설정합니다. 0이면 무적을 적용하지 않습니다.</summary>
        public void ConfigureHitInvulnerability(float duration)
        {
            _hitInvulnerabilityDuration = duration;
        }

        /// <summary>최대 체력을 늘리고 늘어난 만큼 현재 체력도 채웁니다.</summary>
        public void IncreaseMaxHealth(float amount)
        {
            MaxHealth += amount;
            _currentHealth.Value += amount;
        }

        /// <summary>체력을 최대로 채웁니다. 사망 상태는 되살리지 않습니다.</summary>
        public void RestoreFull()
        {
            if (_isDead.Value) return;

            _currentHealth.Value = MaxHealth;
        }

        public bool TakeDamage(float damageAmount)
        {
            // Unity가 갱신하는 게임 시각을 피해 요청 시 읽어 무적 종료 시각과 비교한다.
            float now = Time.time;
            if (_isDead.Value || IsInvulnerable || damageAmount <= 0f || now < _invulnerableUntil)
                return false;

            // 체력 변경 알림은 즉시 전달된다. 구독 중에 들어오는 후속 피해도 막도록 무적 종료 시각을 먼저 기록한다.
            _invulnerableUntil = now + _hitInvulnerabilityDuration;
            _currentHealth.Value = Mathf.Max(_currentHealth.Value - damageAmount, 0f);
            Damaged?.Invoke();
            if (_currentHealth.Value <= 0f)
            {
                _isDead.Value = true;
                Died?.Invoke();
            }

            return true;
        }
    }
}
