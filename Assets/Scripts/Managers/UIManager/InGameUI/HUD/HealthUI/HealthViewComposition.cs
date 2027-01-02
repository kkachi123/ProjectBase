namespace ProjectRE
{
    using UnityEngine;

    /// <summary>현재 Player의 체력을 막대의 채움과 길이에 연결한다.</summary>
    public class HealthViewComposition : MonoBehaviour
    {
        [SerializeField] private HealthView view;
        [SerializeField] private HealthBarLength _length;

        private void OnEnable()
        {
            Managers.Instance.Player.OnPlayerChanged += BindPlayer;
            BindPlayer(Managers.Instance.Player.CurrentPlayer);
        }

        private void OnDisable()
        {
            Managers.Instance.Player.OnPlayerChanged -= BindPlayer;
            Unbind();
        }

        private void BindPlayer(PlayerController player)
        {
            if (player == null)
            {
                Unbind();
                return;
            }

            view.Bind(player.Health);
            _length.Bind(player.Health);
        }

        private void Unbind()
        {
            view.Unbind();
            _length.Unbind();
        }
    }
}
