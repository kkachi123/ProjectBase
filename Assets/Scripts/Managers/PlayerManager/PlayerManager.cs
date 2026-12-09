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

    public void Register(PlayerInput input) => Input = input;
    // 리스폰 시 새 Player가 먼저 등록되므로, 제거되는 이전 입력만 해제한다.
    public void Unregister(PlayerInput input)
    {
        if (Input == input) Input = null;
    }

    public void RegisterPlayer(PlayerController player)
    {
        CurrentPlayer = player;
        OnPlayerChanged?.Invoke(CurrentPlayer);
    }

    public void UnregisterPlayer(PlayerController player)
    {
        if (CurrentPlayer != player) return;

        CurrentPlayer = null;
        OnPlayerChanged?.Invoke(null);
    }
}
}
