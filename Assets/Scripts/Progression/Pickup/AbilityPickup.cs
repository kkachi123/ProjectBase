namespace ProjectRE
{
    using UnityEngine;

    /// <summary>닿으면 지정한 능력을 해금하는 1회성 획득 지점.</summary>
    public class AbilityPickup : OneTimePickup
    {
        [SerializeField] private AbilityDefinition _ability;

        protected override void OnPickedUp(WorldState world) => world.UnlockAbility(_ability.Id);

        protected override string NotificationMessage => $"능력 획득: {_ability.DisplayName}";
    }
}
