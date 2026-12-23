namespace ProjectRE
{
    using UnityEngine;

    /// <summary>열면 지정한 강화 조각을 얻는 1회성 획득 지점.</summary>
    public class UpgradePickup : OneTimePickup
    {
        [SerializeField] private UpgradeDefinition _upgrade;

        protected override void OnPickedUp(WorldState world) => world.AddUpgrade(_upgrade.Id);

        protected override string NotificationMessage => $"{_upgrade.DisplayName} 획득";
    }
}
