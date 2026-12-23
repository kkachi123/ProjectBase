namespace ProjectRE
{
using UnityEngine;

public class HealthViewComposition : MonoBehaviour
{
    [SerializeField] private HealthView view;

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

        view.Bind(new HealthViewModel(player.Health));
    }
}
}
