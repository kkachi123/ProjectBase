namespace ProjectRE
{
using UnityEngine;

public class StaminaViewComposition : MonoBehaviour
{
    [SerializeField] private StaminaView view;

    private void OnEnable()
    {
        if (Managers.Instance == null) return;

        Managers.Instance.Player.OnPlayerChanged += BindPlayer;
        BindPlayer(Managers.Instance.Player.CurrentPlayer);
    }

    private void OnDisable()
    {
        if (Managers.Instance == null) return;

        Managers.Instance.Player.OnPlayerChanged -= BindPlayer;
        view.Unbind();
    }

    private void BindPlayer(PlayerController player)
    {
        if (player == null)
        {
            view.Unbind();
            return;
        }

        view.Bind(new StaminaViewModel(player.Stamina));
    }
}
}
