namespace ProjectRE
{
    using UnityEngine;

    /// <summary>열면 지정한 능력을 해금하고 조작을 알려 주는 1회성 획득 지점.</summary>
    public class AbilityPickup : OneTimePickup
    {
        [SerializeField] private AbilityDefinition _ability;

        protected override void OnPickedUp(WorldState world)
        {
            world.UnlockAbility(_ability.Id);
            Managers.Instance.UI.InGameUI.ControlHints.Show(_ability.ControlHint);
        }

        protected override string NotificationMessage => $"능력 획득: {_ability.DisplayName}";
    }
}
