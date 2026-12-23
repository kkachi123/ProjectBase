namespace ProjectRE
{
using UnityEngine;
/// <summary>
/// 좌우 이동 실행과 정지.
/// </summary>
public class GroundedMovementHandler2D : IAgentMovementStop
{
    private GroundedMotor2D _motor;
    private GroundedMotorData _data;

    public GroundedMovementHandler2D(GroundedMotor2D motor, GroundedMotorData data)
    {
        _motor = motor;
        _data = data;
    }

    /// <summary>이동 속도로 입력 방향 이동 적용.</summary>
    public void HandleMove(Vector2 moveVec)
    {
        _motor.Move(moveVec, _data.moveSpeed);
    }

    // 수직 속도·중력 유지 후 수평 이동만 정지.
    public void Stop() => _motor.StopHorizontal();
}
}
