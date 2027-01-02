namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지금 상호작용할 수 있는 대상 위에 조작과 할 일을 띄운다.</summary>
    [DefaultExecutionOrder(200)] // 카메라 추적과 흔들림이 끝난 위치에 맞춘다.
    public sealed class InteractionPromptView : MonoBehaviour
    {
        [SerializeField] private ControlHintRow _row;
        [Tooltip("대상의 상호작용 영역 위로 띄우는 높이입니다.")]
        [SerializeField, Min(0f)] private float _height = 0.6f;

        private PlayerInteractionHandler _interaction;
        private IInteractable _shownTarget;

        private void OnEnable()
        {
            Managers.Instance.Player.OnPlayerChanged += BindPlayer;
            BindPlayer(Managers.Instance.Player.CurrentPlayer);
        }

        private void OnDisable() => Managers.Instance.Player.OnPlayerChanged -= BindPlayer;

        private void BindPlayer(PlayerController player) =>
            _interaction = player != null ? player.GetComponent<PlayerInteractionHandler>() : null;

        private void LateUpdate()
        {
            IInteractable target = _interaction != null ? _interaction.AvailableTarget : null;
            if (target != _shownTarget) Show(target);
            if (target != null) Follow(_interaction.TargetBounds);
        }

        private void Show(IInteractable target)
        {
            _shownTarget = target;
            _row.gameObject.SetActive(target != null);
            if (target != null)
                _row.Show(new ControlHint { Action = ControlAction.Interact, Text = target.ActionName });
        }

        private void Follow(Bounds bounds)
        {
            var top = new Vector3(bounds.center.x, bounds.max.y + _height);
            _row.transform.position = (Vector2)Managers.Instance.Camera.CurrentCamera.WorldToScreenPoint(top);
        }
    }
}
