namespace ProjectRE
{
    using UnityEngine;

    /// <summary>불의 점화와 소화를 반복하고 활성 상태에만 접촉 피해를 적용한다.</summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(Animator), typeof(TrapContactDamage))]
    public sealed class FireTrap : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float _onDuration = 2f;
        [SerializeField, Min(0.1f)] private float _offDuration = 2f;
        [SerializeField] private Sprite _offSprite;
        [Tooltip("불이 켜져 있는 동안에만 보이는 그림입니다. 주변 벽에 비친 빛에 사용합니다.")]
        [SerializeField] private SpriteRenderer[] _burningVisuals;
        [SerializeField] private SustainedSoundEmitter _burningSound;

        private SpriteRenderer _spriteRenderer;
        private Animator _animator;
        private TrapContactDamage _contactDamage;
        private Collider2D _damageCollider;
        private bool _burning;
        private float _remaining;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _animator = GetComponent<Animator>();
            _contactDamage = GetComponent<TrapContactDamage>();
            _damageCollider = GetComponent<Collider2D>();
        }

        private void OnEnable() => SetBurning(true);

        private void OnDisable() => SetBurning(false);

        private void Update()
        {
            _remaining -= Time.deltaTime;
            if (_remaining <= 0f) SetBurning(!_burning);
        }

        private void SetBurning(bool value)
        {
            _burning = value;
            _remaining = Mathf.Max(0.1f, value ? _onDuration : _offDuration);
            _contactDamage.enabled = value;
            _damageCollider.enabled = value;
            _animator.enabled = value;
            _burningSound.enabled = value;
            foreach (SpriteRenderer visual in _burningVisuals)
                visual.enabled = value;
            if (value)
                _animator.Play(0, 0, 0f);
            else
                _spriteRenderer.sprite = _offSprite;
        }
    }
}
