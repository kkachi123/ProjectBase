namespace ProjectRE
{
    using System;

    public class TestPlayerManager
    {
        public InventorySystem Inventory { get; } = new();
        public PlayerEquipment Equipment { get; } = new();
        public event Action<PlayerController> OnPlayerChanged;

        public PlayerController CurrentPlayer { get; private set; }
        public PlayerInput Input { get; private set; }

        /// <summary>Player와 그 입력을 현재 대상으로 등록하고 교체를 알린다.</summary>
        public void RegisterPlayer(PlayerController player)
        {
            CurrentPlayer = player;
            Input = player.GetComponent<PlayerInput>();
            OnPlayerChanged?.Invoke(CurrentPlayer);
        }

        public void UnregisterPlayer(PlayerController player)
        {
            if (CurrentPlayer != player) return;

            CurrentPlayer = null;
            Input = null;
            OnPlayerChanged?.Invoke(null);
        }
    }
}
