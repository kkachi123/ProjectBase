namespace ProjectRE
{
    using System;
    using UnityEngine;
    public interface IAgentCombatInput
    {
        event Action OnAttackRequested;
    }

    public interface IAgentMovementInput
    {
        Vector2 GetMovementInput();
    }

    public interface IAgentJumpInput
    {
        // 점프 입력이 발생했을 때 호출되는 이벤트
        event Action OnJumpRequested;

        /// <summary>점프 키를 누르고 있는 동안 true.</summary>
        bool IsJumpHeld { get; }
    }

    public interface IAgentDashInput
    {
        event Action OnDashRequested;
    }
}
