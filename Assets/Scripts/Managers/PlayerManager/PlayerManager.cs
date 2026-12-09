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

        /// <summary>Trigger에 닿은 Collider가 현재 Player의 몸통인지 확인한다.</summary>
        public bool IsCurrentPlayer(UnityEngine.Collider2D other) =>
            CurrentPlayer != null && other.attachedRigidbody != null && other.attachedRigidbody.gameObject == CurrentPlayer.gameObject;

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
