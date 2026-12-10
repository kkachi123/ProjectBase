namespace ProjectRE
{
    using UnityEngine;

    /// <summary>닿으면 지정한 장비를 장착하는 1회성 획득 지점.</summary>
    public class EquipmentPickup : OneTimePickup
    {
        [SerializeField] private EquipmentDefinition _equipment;

        protected override void OnPickedUp(WorldState world) => world.Equip(_equipment.Id);

        protected override string NotificationMessage => $"장비 장착: {_equipment.DisplayName}";
    }
}
