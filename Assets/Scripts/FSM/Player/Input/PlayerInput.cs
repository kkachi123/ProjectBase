namespace ProjectRE
{
    using UnityEngine;
    using UnityEngine.InputSystem;

    public class PlayerInput : MonoBehaviour , IAgentMovementInput , IAgentJumpInput , IAgentDashInput , IAgentCombatInput
    {
        public PlayerInputCommands inputActions;

        public Vector2 Horizontal { get; private set; }
        public event System.Action OnJumpRequested;
        public event System.Action OnDashRequested;
        public event System.Action OnAttackRequested;
        public event System.Action OnInteractRequested;

        public bool IsInputBlocked { get; private set; }
        public bool IsJumpHeld => !IsInputBlocked && inputActions.gamePlay.Jump.IsPressed();

        public void SetInputBlocked(bool blocked)
        {
            IsInputBlocked = blocked;
        }

        private void Awake()
        {
            inputActions = new PlayerInputCommands();

            inputActions.gamePlay.Move.performed += MoveInput;
            inputActions.gamePlay.Move.canceled += MoveInput;

            inputActions.gamePlay.Jump.performed += JumpInput;

            inputActions.gamePlay.Dash.performed += DashInput;

            inputActions.gamePlay.Attack.performed += AttackInput;

            inputActions.gamePlay.Interact.performed += InteractInput;
        }

        public Vector2 GetMovementInput()
        {
            return IsInputBlocked ? Vector2.zero : Horizontal;
        }

        public void MoveInput(InputAction.CallbackContext context)
        {
            if (context.canceled)
            {
                Horizontal = Vector2.zero;
                return;
            }
            Vector2 input = context.ReadValue<Vector2>();
            Horizontal = input.normalized;
        }

        public void JumpInput(InputAction.CallbackContext context)
        {
            if (!IsInputBlocked)
                OnJumpRequested?.Invoke();
        }

        private void AttackInput(InputAction.CallbackContext context)
        {
            if (!IsInputBlocked)
                OnAttackRequested?.Invoke();
        }

        private void DashInput(InputAction.CallbackContext context)
        {
            if (!IsInputBlocked)
                OnDashRequested?.Invoke();
        }

        private void InteractInput(InputAction.CallbackContext context)
        {
            if (!IsInputBlocked)
                OnInteractRequested?.Invoke();
        }

        private void OnEnable() => inputActions.Enable();

        private void OnDisable() => inputActions.Disable();
    }
}
