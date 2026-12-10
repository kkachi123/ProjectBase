namespace ProjectRE
{
    using UnityEngine;

    /// <summary>월드 상태의 장착 장비 수치를 Player 최대 체력과 근접 피해 보정값에 반영한다.</summary>
    [RequireComponent(typeof(Health), typeof(AgentMeleeHitHandler2D))]
    public class PlayerEquipmentApplier : MonoBehaviour
    {
        [SerializeField] private EquipmentCatalog _catalog;

        private Health _health;
        private AgentMeleeHitHandler2D _hitHandler;
        private WorldState _world;
        private float _appliedMaxHealthBonus;

        private void Awake()
        {
            _health = GetComponent<Health>();
            _hitHandler = GetComponent<AgentMeleeHitHandler2D>();
        }

        // 체력 초기화(AgentController.Awake)가 끝난 뒤 반영한다.
        private void Start()
        {
            // Managers 없이 실행한 Scene(InGame 등)에는 월드 상태가 없다.
            if (Managers.Instance == null) return;

            _world = Managers.Instance.World;
            _world.Changed += Apply;
            Apply();
        }

        private void OnDestroy()
        {
            if (_world != null)
                _world.Changed -= Apply;
        }

        private void Apply()
        {
            float attackBonus = 0f;
            float maxHealthBonus = 0f;
            foreach (string id in _world.Equipment)
            {
                EquipmentDefinition definition = _catalog.Find(id);
                attackBonus += definition.AttackBonus;
                maxHealthBonus += definition.MaxHealthBonus;
            }

            _hitHandler.DamageBonus = attackBonus;

            // 장비는 해제되지 않으므로 늘어난 보너스만 더한다.
            if (maxHealthBonus > _appliedMaxHealthBonus)
            {
                _health.IncreaseMaxHealth(maxHealthBonus - _appliedMaxHealthBonus);
                _appliedMaxHealthBonus = maxHealthBonus;
            }
        }
    }
}
