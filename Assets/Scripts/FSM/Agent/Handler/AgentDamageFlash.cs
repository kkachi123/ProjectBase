namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Agent의 비치명 체력 감소를 감지해 Visual 색상만 잠깐 바꾼다.</summary>
    public sealed class AgentDamageFlash : MonoBehaviour
    {
        private const float FlashDuration = 0.12f;
        private static readonly Color DamageTint = new(1f, 0.48f, 0.48f);

        [Tooltip("피해를 감지할 Agent의 체력입니다. 컴포넌트를 붙일 때 부모에서 채웁니다.")]
        [SerializeField] private Health _health;
        [Tooltip("함께 깜빡일 Renderer입니다. 컴포넌트를 붙일 때 자식 SpriteRenderer로 채웁니다.")]
        [SerializeField] private SpriteRenderer[] _renderers;

        private Color[] _originalColors;
        private float _flashUntil;

        private void Reset()
        {
            _health = GetComponentInParent<Health>(true);
            _renderers = GetComponentsInChildren<SpriteRenderer>(true);
        }

        private void Awake()
        {
            // SPUM 캐릭터처럼 부위마다 색이 다를 수 있어 Renderer별 원래 색을 기억한다.
            _originalColors = new Color[_renderers.Length];
            for (int i = 0; i < _renderers.Length; i++)
                _originalColors[i] = _renderers[i].color;
        }

        private void OnEnable() => _health.Damaged += Flash;

        private void Update()
        {
            if (_flashUntil > 0f && Time.time >= _flashUntil)
                ResetColor();
        }

        private void OnDisable()
        {
            _health.Damaged -= Flash;
            // 연출 중 비활성화되어도 다음 활성화에서 원래 색으로 시작한다.
            ResetColor();
        }

        private void Flash()
        {
            if (_health.CurrentHealth.Value <= 0f) return;

            for (int i = 0; i < _renderers.Length; i++)
                _renderers[i].color = _originalColors[i] * DamageTint;
            _flashUntil = Time.time + FlashDuration;
        }

        private void ResetColor()
        {
            for (int i = 0; i < _renderers.Length; i++)
                _renderers[i].color = _originalColors[i];
            _flashUntil = 0f;
        }
    }
}
